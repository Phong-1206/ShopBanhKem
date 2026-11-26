using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SweetCakeShop.Constants;
using SweetCakeShop.Data;
using SweetCakeShop.Helpers;
using SweetCakeShop.Services;
using System;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SweetCakeShop.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/sepay")]
    public class SepayWebhookController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IOrderInventoryService _inventoryService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<SepayWebhookController> _logger;

        public SepayWebhookController(
            ApplicationDbContext context,
            IOrderInventoryService inventoryService,
            IConfiguration configuration,
            ILogger<SepayWebhookController> logger)
        {
            _context = context;
            _inventoryService = inventoryService;
            _configuration = configuration;
            _logger = logger;
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> Receive([FromBody] JsonElement payload)
        {
            _logger.LogInformation("Received SePay webhook payload: {Payload}", payload.GetRawText());

            try
            {
                // Trích xuất kiểu giao dịch (tiền vào/tiền ra)
                string transferType = GetStringProperty(payload, "transferType") ?? "in";
                if (!string.Equals(transferType, "in", StringComparison.OrdinalIgnoreCase))
                {
                    return Ok(new { success = true });
                }

                // Trích xuất mã thanh toán, nội dung và mô tả
                string code = GetStringProperty(payload, "code") ?? string.Empty;
                string content = GetStringProperty(payload, "content") ?? string.Empty;
                string description = GetStringProperty(payload, "description") ?? string.Empty;

                // Trích xuất số tiền chuyển khoản
                decimal transferAmount = GetDecimalProperty(payload, "transferAmount");

                var prefix = (_configuration["SePay:PaymentCodePrefix"] ?? "DH").Trim().ToUpperInvariant();

                if (string.IsNullOrWhiteSpace(code))
                    code = ExtractCodeFromContent(content, prefix) ?? string.Empty;

                if (string.IsNullOrWhiteSpace(code))
                    code = ExtractCodeFromContent(description, prefix) ?? string.Empty;

                if (string.IsNullOrWhiteSpace(code) || !code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("SePay webhook code missing or invalid prefix. Content={Content}", content);
                    return Ok(new { success = true });
                }

                var suffix = code[prefix.Length..];
                if (!int.TryParse(suffix, out var orderId))
                {
                    _logger.LogWarning("SePay webhook could not parse OrderId from suffix '{Suffix}'", suffix);
                    return Ok(new { success = true });
                }

                var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
                if (order == null)
                {
                    _logger.LogWarning("SePay webhook did not find matching order #{OrderId}", orderId);
                    return Ok(new { success = true });
                }

                var expectedAmount = decimal.ToInt64(decimal.Round(order.TotalPrice, 0, MidpointRounding.AwayFromZero));
                if (transferAmount < expectedAmount)
                {
                    _logger.LogWarning(
                        "SePay webhook amount mismatch for order {OrderId}. Received={Received}, Expected={Expected}",
                        order.OrderId,
                        transferAmount,
                        expectedAmount);
                    return Ok(new { success = true });
                }

                // Cập nhật trạng thái đơn hàng thành Paid nếu chưa cập nhật
                if (!OrderStatuses.CountsForRevenue(order.Status))
                {
                    order.Status = "Paid";

                    var stockCheck = await _inventoryService.ConfirmAndDeductAsync(order);
                    if (!stockCheck.IsAvailable)
                    {
                        _logger.LogWarning(
                            "SePay webhook matched order {OrderId} but inventory deduction returned: {Message}",
                            order.OrderId,
                            stockCheck.Message);
                    }

                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Order #{OrderId} successfully updated to 'Paid' via SePay Webhook.", order.OrderId);
                }

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing SePay webhook");
                return Ok(new { success = true });
            }
        }

        private static string? GetStringProperty(JsonElement element, string propertyName)
        {
            if (element.TryGetProperty(propertyName, out var prop) && prop.ValueKind == JsonValueKind.String)
            {
                return prop.GetString();
            }
            return null;
        }

        private static decimal GetDecimalProperty(JsonElement element, string propertyName)
        {
            if (element.TryGetProperty(propertyName, out var prop))
            {
                if (prop.ValueKind == JsonValueKind.Number)
                    return prop.GetDecimal();
                if (prop.ValueKind == JsonValueKind.String && decimal.TryParse(prop.GetString(), out var val))
                    return val;
            }
            return 0;
        }

        private static string? ExtractCodeFromContent(string? content, string prefix)
        {
            if (string.IsNullOrWhiteSpace(content))
                return null;

            var match = Regex.Match(
                content,
                $@"{Regex.Escape(prefix)}\s*([0-9]+)",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            return match.Success
                ? $"{prefix}{match.Groups[1].Value}".ToUpperInvariant()
                : null;
        }
    }
}