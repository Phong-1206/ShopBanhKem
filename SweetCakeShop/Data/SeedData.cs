using Microsoft.EntityFrameworkCore;
using SweetCakeShop.Constants;
using SweetCakeShop.Helpers;
using SweetCakeShop.Models;

namespace SweetCakeShop.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());
            // Use migrations to update database schema. EnsureCreated() bypasses migrations
            // and will break migration-based workflows. Use Migrate() so pending
            // migrations are applied automatically at startup.
            context.Database.Migrate();

            Console.WriteLine("Bắt đầu seed dữ liệu mới...");

            var categories = new Category[]
            {   
                new Category { CategoryName = "Bánh kem" },
                new Category { CategoryName = "Bánh bông lan" },
                new Category { CategoryName = "Bánh quy" },
                new Category { CategoryName = "Bánh mì" },
                new Category { CategoryName = "Bánh mousse" },
                new Category { CategoryName = "Tiramisu" }
            };

            if (!context.Categories.Any())
            {
                context.Categories.AddRange(categories);
                context.SaveChanges();
            }
            else
            {
                categories = context.Categories.ToArray();
            }

            var products = new Product[]
{
                // Bánh kem
                new Product
                {
                    ProductName = "Bánh kem dâu tây",
                    Price = 350000,
                    Description = "Bánh kem tươi với dâu tây tươi ngon",
                    Image = "/images/sp2.jpg",
                    CategoryId = categories[0].CategoryId
                },
                new Product
                {
                    ProductName = "Bánh kem socola",
                    Price = 380000,
                    Description = "Bánh kem socola Bỉ cao cấp",
                    Image = "/images/sp1.jpg",
                    CategoryId = categories[0].CategoryId
                },
                new Product
                {
                    ProductName = "Bánh kem vanilla",
                    Price = 320000,
                    Description = "Bánh kem vanilla cổ điển",
                    Image = "/images/sp3.jpg",
                    CategoryId = categories[0].CategoryId
                },
                new Product
                {
                    ProductName = "Bánh kem việt quất",
                    Price = 400000,
                    Description = "Bánh kem việt quất đỉnh và ngon điên",
                    Image = "/images/sp15.jpg",
                    CategoryId = categories[0].CategoryId
                },
                new Product
                {
                    ProductName = "Bánh kem thần tiên",
                    Price = 300000,
                    Description = "Bánh kem ăn vô như lạc vào chốn bồng lai",
                    Image = "/images/sp16.jpg",
                    CategoryId = categories[0].CategoryId
                },

                // Bánh bông lan
                new Product
                {
                    ProductName = "Bánh bông lan trứng muối",
                    Price = 120000,
                    Description = "Bánh bông lan trứng muối thơm ngon",
                    Image = "/images/sp4.jpg",
                    CategoryId = categories[1].CategoryId
                },
                new Product
                {
                    ProductName = "Bánh bông lan phô mai",
                    Price = 150000,
                    Description = "Bánh bông lan phô mai Nhật Bản",
                    Image = "/images/sp5.jpg",
                    CategoryId = categories[1].CategoryId
                },
                new Product
                {
                    ProductName = "Bánh bông lan truyền thống",
                    Price = 90000,
                    Description = "Bánh bông lan theo công thức truyền thống",
                    Image = "/images/sp6.jpg",
                    CategoryId = categories[1].CategoryId
                },

                // Bánh quy
                new Product
                {
                    ProductName = "Bánh quy bơ",
                    Price = 80000,
                    Description = "Bánh quy bơ thơm ngon giòn tan",
                    Image = "/images/sp7.jpg",
                    CategoryId = categories[2].CategoryId
                },
                new Product
                {
                    ProductName = "Bánh quy socola chip",
                    Price = 95000,
                    Description = "Bánh quy với socola chip cao cấp",
                    Image = "/images/sp8.jpg",
                    CategoryId = categories[2].CategoryId
                },
                new Product
                {
                    ProductName = "Bánh quy socola bảy màu",
                    Price = 100000,
                    Description = "Bánh quy với socola với nhiều màu sắc cao cấp",
                    Image = "/images/sp18.jpg",
                    CategoryId = categories[2].CategoryId
                },new Product
                {
                    ProductName = "Bánh mì baguette",
                    Price = 25000,
                    Description = "Bánh mì baguette truyền thống Pháp",
                    Image = "/images/sp9.jpg",
                    CategoryId = categories[3].CategoryId
                },
                new Product
                {
                    ProductName = "Bánh mì sandwich",
                    Price = 30000,
                    Description = "Bánh mì sandwich mềm mịn",
                    Image = "/images/sp10.jpg",
                    CategoryId = categories[3].CategoryId
                },
                new Product
                {
                    ProductName = "Bánh mì bơ tỏi",
                    Price = 35000,
                    Description = "Bánh mì bơ tỏi thơm phức giòn rụm",
                    Image = "/images/sp20.jpg",
                    CategoryId = categories[3].CategoryId
                },new Product
                {
                    ProductName = "Mousse socola",
                    Price = 180000,
                    Description = "Mousse socola Bỉ thơm ngon",
                    Image = "/images/sp11.jpg",
                    CategoryId = categories[4].CategoryId
                },
                new Product
                {
                    ProductName = "Mousse dâu tây",
                    Price = 170000,
                    Description = "Mousse dâu tây tươi mát",
                    Image = "/images/sp12.jpg",
                    CategoryId = categories[4].CategoryId
                },
                new Product
                {
                    ProductName = "Mousse xoài",
                    Price = 200000,
                    Description = "Mousse xoài tươi mát chua chua ngọt ngọt phù hợp cho mùa hè",
                    Image = "/images/sp19.jpg",
                    CategoryId = categories[4].CategoryId
                },new Product
                {
                    ProductName = "Tiramisu truyền thống",
                    Price = 250000,
                    Description = "Tiramisu Ý truyền thống",
                    Image = "/images/sp13.jpg",
                    CategoryId = categories[5].CategoryId
                },
                new Product
                {
                    ProductName = "Tiramisu Mango",
                    Price = 260000,
                    Description = "Tiramisu xoài tạo nên mùi vị chua ngọt thoải mái",
                    Image = "/images/sp17.jpg",
                    CategoryId = categories[5].CategoryId
                },
                new Product
                {
                    ProductName = "Tiramisu matcha",
                    Price = 280000,
                    Description = "Tiramisu với matcha Nhật Bản",
                    Image = "/images/sp14.jpg",
                    CategoryId = categories[5].CategoryId
                }
            };

            var isFirstRun = !context.Products.Any();
            if (isFirstRun)
            {
                context.Products.AddRange(products);
                context.SaveChanges();
            }
            else
            {
                products = context.Products.ToArray();
            }

            var ingredients = new Ingredient[]
            {
                new Ingredient { Name = "Bột mì", Quantity = 50000, Measurement = "gram" },
                new Ingredient { Name = "Trứng gà", Quantity = 1000, Measurement = "quả" },
                new Ingredient { Name = "Đường", Quantity = 30000, Measurement = "gram" },
                new Ingredient { Name = "Sữa tươi", Quantity = 20000, Measurement = "ml" },
                new Ingredient { Name = "Bơ lạt", Quantity = 15000, Measurement = "gram" },
                new Ingredient { Name = "Kem tươi", Quantity = 12000, Measurement = "ml" },
                new Ingredient { Name = "Socola", Quantity = 10000, Measurement = "gram" },
                new Ingredient { Name = "Dâu tây", Quantity = 8000, Measurement = "gram" },
                new Ingredient { Name = "Phô mai", Quantity = 7000, Measurement = "gram" },
                new Ingredient { Name = "Bột matcha", Quantity = 2000, Measurement = "gram" }
            };

            if (!context.Ingredients.Any())
            {
                context.Ingredients.AddRange(ingredients);
                context.SaveChanges();
            }
            else
            {
                ingredients = context.Ingredients.ToArray();
            }

            var productMap = context.Products.ToDictionary(p => p.ProductName, p => p.ProductId);
            var ingredientMap = context.Ingredients.ToDictionary(i => i.Name, i => i.IngredientID);

            var defaultRecipes = new (string ProductName, string IngredientName, decimal Quantity)[]
            {
                // 1. BÃ¡nh kem dÃ¢u tÃ¢y
                ("BÃ¡nh kem dÃ¢u tÃ¢y", "Bá»™t mÃ¬", 300),
                ("BÃ¡nh kem dÃ¢u tÃ¢y", "Trá»©ng gÃ ", 6),
                ("BÃ¡nh kem dÃ¢u tÃ¢y", "ÄÆ°á»ng", 120),
                ("BÃ¡nh kem dÃ¢u tÃ¢y", "Kem tÆ°Æ¡i", 250),
                ("BÃ¡nh kem dÃ¢u tÃ¢y", "DÃ¢u tÃ¢y", 200),
                ("BÃ¡nh kem dÃ¢u tÃ¢y", "Sá»¯a tÆ°Æ¡i", 100),

                // 2. BÃ¡nh kem socola
                ("BÃ¡nh kem socola", "Bá»™t mÃ¬", 320),
                ("BÃ¡nh kem socola", "Trá»©ng gÃ ", 6),
                ("BÃ¡nh kem socola", "ÄÆ°á»ng", 130),
                ("BÃ¡nh kem socola", "Socola", 180),
                ("BÃ¡nh kem socola", "Kem tÆ°Æ¡i", 220),
                ("BÃ¡nh kem socola", "BÆ¡ láº¡t", 50),

                // 3. BÃ¡nh kem vanilla
                ("BÃ¡nh kem vanilla", "Bá»™t mÃ¬", 300),
                ("BÃ¡nh kem vanilla", "Trá»©ng gÃ ", 6),
                ("BÃ¡nh kem vanilla", "ÄÆ°á»ng", 120),
                ("BÃ¡nh kem vanilla", "Kem tÆ°Æ¡i", 250),
                ("BÃ¡nh kem vanilla", "Sá»¯a tÆ°Æ¡i", 120),
                ("BÃ¡nh kem vanilla", "BÆ¡ láº¡t", 60),

                // 4. BÃ¡nh kem viá»‡t quáº¥t
                ("BÃ¡nh kem viá»‡t quáº¥t", "Bá»™t mÃ¬", 300),
                ("BÃ¡nh kem viá»‡t quáº¥t", "Trá»©ng gÃ ", 5),
                ("BÃ¡nh kem viá»‡t quáº¥t", "ÄÆ°á»ng", 110),
                ("BÃ¡nh kem viá»‡t quáº¥t", "Kem tÆ°Æ¡i", 240),
                ("BÃ¡nh kem viá»‡t quáº¥t", "Sá»¯a tÆ°Æ¡i", 100),
                ("BÃ¡nh kem viá»‡t quáº¥t", "PhÃ´ mai", 80),

                // 5. BÃ¡nh kem tháº§n tiÃªn
                ("BÃ¡nh kem tháº§n tiÃªn", "Bá»™t mÃ¬", 280),
                ("BÃ¡nh kem tháº§n tiÃªn", "Trá»©ng gÃ ", 6),
                ("BÃ¡nh kem tháº§n tiÃªn", "ÄÆ°á»ng", 140),
                ("BÃ¡nh kem tháº§n tiÃªn", "Kem tÆ°Æ¡i", 260),
                ("BÃ¡nh kem tháº§n tiÃªn", "Sá»¯a tÆ°Æ¡i", 100),
                ("BÃ¡nh kem tháº§n tiÃªn", "BÆ¡ láº¡t", 70),

                // 6. BÃ¡nh bÃ´ng lan trá»©ng muá»‘i
                ("BÃ¡nh bÃ´ng lan trá»©ng muá»‘i", "Bá»™t mÃ¬", 250),
                ("BÃ¡nh bÃ´ng lan trá»©ng muá»‘i", "Trá»©ng gÃ ", 6),
                ("BÃ¡nh bÃ´ng lan trá»©ng muá»‘i", "ÄÆ°á»ng", 90),
                ("BÃ¡nh bÃ´ng lan trá»©ng muá»‘i", "BÆ¡ láº¡t", 60),
                ("BÃ¡nh bÃ´ng lan trá»©ng muá»‘i", "Sá»¯a tÆ°Æ¡i", 80),
                ("BÃ¡nh bÃ´ng lan trá»©ng muá»‘i", "PhÃ´ mai", 70),

                // 7. BÃ¡nh bÃ´ng lan phÃ´ mai
                ("BÃ¡nh bÃ´ng lan phÃ´ mai", "Bá»™t mÃ¬", 220),
                ("BÃ¡nh bÃ´ng lan phÃ´ mai", "PhÃ´ mai", 200),
                ("BÃ¡nh bÃ´ng lan phÃ´ mai", "Trá»©ng gÃ ", 5),
                ("BÃ¡nh bÃ´ng lan phÃ´ mai", "BÆ¡ láº¡t", 80),
                ("BÃ¡nh bÃ´ng lan phÃ´ mai", "Sá»¯a tÆ°Æ¡i", 100),
                ("BÃ¡nh bÃ´ng lan phÃ´ mai", "ÄÆ°á»ng", 100),

                // 8. BÃ¡nh bÃ´ng lan truyá»n thá»‘ng
                ("BÃ¡nh bÃ´ng lan truyá»n thá»‘ng", "Bá»™t mÃ¬", 250),
                ("BÃ¡nh bÃ´ng lan truyá»n thá»‘ng", "Trá»©ng gÃ ", 5),
                ("BÃ¡nh bÃ´ng lan truyá»n thá»‘ng", "ÄÆ°á»ng", 100),
                ("BÃ¡nh bÃ´ng lan truyá»n thá»‘ng", "BÆ¡ láº¡t", 50),
                ("BÃ¡nh bÃ´ng lan truyá»n thá»‘ng", "Sá»¯a tÆ°Æ¡i", 90),

                // 9. BÃ¡nh quy bÆ¡
                ("BÃ¡nh quy bÆ¡", "Bá»™t mÃ¬", 300),
                ("BÃ¡nh quy bÆ¡", "BÆ¡ láº¡t", 180),
                ("BÃ¡nh quy bÆ¡", "ÄÆ°á»ng", 100),
                ("BÃ¡nh quy bÆ¡", "Trá»©ng gÃ ", 2),
                ("BÃ¡nh quy bÆ¡", "Sá»¯a tÆ°Æ¡i", 40),

                // 10. BÃ¡nh quy socola chip
                ("BÃ¡nh quy socola chip", "Bá»™t mÃ¬", 280),
                ("BÃ¡nh quy socola chip", "BÆ¡ láº¡t", 150),
                ("BÃ¡nh quy socola chip", "ÄÆ°á»ng", 100),
                ("BÃ¡nh quy socola chip", "Socola", 120),
                ("BÃ¡nh quy socola chip", "Trá»©ng gÃ ", 2),

                // 11. BÃ¡nh quy socola báº£y mÃ u
                ("BÃ¡nh quy socola báº£y mÃ u", "Bá»™t mÃ¬", 290),
                ("BÃ¡nh quy socola báº£y mÃ u", "BÆ¡ láº¡t", 160),
                ("BÃ¡nh quy socola báº£y mÃ u", "ÄÆ°á»ng", 110),
                ("BÃ¡nh quy socola báº£y mÃ u", "Socola", 100),
                ("BÃ¡nh quy socola báº£y mÃ u", "Trá»©ng gÃ ", 2),

                // 12. BÃ¡nh mÃ¬ baguette
                ("BÃ¡nh mÃ¬ baguette", "Bá»™t mÃ¬", 400),
                ("BÃ¡nh mÃ¬ baguette", "Sá»¯a tÆ°Æ¡i", 150),
                ("BÃ¡nh mÃ¬ baguette", "BÆ¡ láº¡t", 30),
                ("BÃ¡nh mÃ¬ baguette", "ÄÆ°á»ng", 20),

                // 13. BÃ¡nh mÃ¬ sandwich
                ("BÃ¡nh mÃ¬ sandwich", "Bá»™t mÃ¬", 380),
                ("BÃ¡nh mÃ¬ sandwich", "Sá»¯a tÆ°Æ¡i", 180),
                ("BÃ¡nh mÃ¬ sandwich", "BÆ¡ láº¡t", 50),
                ("BÃ¡nh mÃ¬ sandwich", "ÄÆ°á»ng", 40),
                ("BÃ¡nh mÃ¬ sandwich", "Trá»©ng gÃ ", 2),

                // 14. BÃ¡nh mÃ¬ bÆ¡ tá»i
                ("BÃ¡nh mÃ¬ bÆ¡ tá»i", "Bá»™t mÃ¬", 350),
                ("BÃ¡nh mÃ¬ bÆ¡ tá»i", "BÆ¡ láº¡t", 120),
                ("BÃ¡nh mÃ¬ bÆ¡ tá»i", "Sá»¯a tÆ°Æ¡i", 100),
                ("BÃ¡nh mÃ¬ bÆ¡ tá»i", "ÄÆ°á»ng", 30),
                ("BÃ¡nh mÃ¬ bÆ¡ tá»i", "PhÃ´ mai", 60),
                ("BÃ¡nh mÃ¬ bÆ¡ tá»i", "Trá»©ng gÃ ", 1),

                // 15. Mousse socola
                ("Mousse socola", "Socola", 220),
                ("Mousse socola", "Kem tÆ°Æ¡i", 250),
                ("Mousse socola", "Trá»©ng gÃ ", 3),
                ("Mousse socola", "ÄÆ°á»ng", 70),
                ("Mousse socola", "Sá»¯a tÆ°Æ¡i", 80),

                // 16. Mousse dÃ¢u tÃ¢y
                ("Mousse dÃ¢u tÃ¢y", "DÃ¢u tÃ¢y", 250),
                ("Mousse dÃ¢u tÃ¢y", "Kem tÆ°Æ¡i", 240),
                ("Mousse dÃ¢u tÃ¢y", "ÄÆ°á»ng", 80),
                ("Mousse dÃ¢u tÃ¢y", "Sá»¯a tÆ°Æ¡i", 60),
                ("Mousse dÃ¢u tÃ¢y", "Bá»™t mÃ¬", 50),

                // 17. Mousse xoÃ i
                ("Mousse xoÃ i", "Kem tÆ°Æ¡i", 250),
                ("Mousse xoÃ i", "ÄÆ°á»ng", 80),
                ("Mousse xoÃ i", "Sá»¯a tÆ°Æ¡i", 100),
                ("Mousse xoÃ i", "PhÃ´ mai", 100),
                ("Mousse xoÃ i", "Bá»™t mÃ¬", 50),

                // 18. Tiramisu truyá»n thá»‘ng
                ("Tiramisu truyá»n thá»‘ng", "PhÃ´ mai", 280),
                ("Tiramisu truyá»n thá»‘ng", "Kem tÆ°Æ¡i", 200),
                ("Tiramisu truyá»n thá»‘ng", "Trá»©ng gÃ ", 4),
                ("Tiramisu truyá»n thá»‘ng", "ÄÆ°á»ng", 100),
                ("Tiramisu truyá»n thá»‘ng", "Bá»™t mÃ¬", 80),

                // 19. Tiramisu Mango
                ("Tiramisu Mango", "PhÃ´ mai", 250),
                ("Tiramisu Mango", "Kem tÆ°Æ¡i", 200),
                ("Tiramisu Mango", "ÄÆ°á»ng", 90),
                ("Tiramisu Mango", "Trá»©ng gÃ ", 3),
                ("Tiramisu Mango", "Sá»¯a tÆ°Æ¡i", 70),

                // 20. Tiramisu matcha
                ("Tiramisu matcha", "PhÃ´ mai", 250),
                ("Tiramisu matcha", "Kem tÆ°Æ¡i", 180),
                ("Tiramisu matcha", "ÄÆ°á»ng", 90),
                ("Tiramisu matcha", "Bá»™t matcha", 25),
                ("Tiramisu matcha", "Trá»©ng gÃ ", 3)
            };

            var existingRecipes = context.Recipes.ToList();
            var existingByProduct = existingRecipes.GroupBy(r => r.ProductID).ToDictionary(g => g.Key, g => g.ToList());

            var dummyFlourId = ingredientMap.GetValueOrDefault("Bá»™t mÃ¬");
            var dummyEggId = ingredientMap.GetValueOrDefault("Trá»©ng gÃ ");
            var dummySugarId = ingredientMap.GetValueOrDefault("ÄÆ°á»ng");

            foreach (var group in defaultRecipes.GroupBy(r => r.ProductName))
            {
                if (!productMap.TryGetValue(group.Key, out var pId)) continue;

                var isDummyFallback = false;
                if (existingByProduct.TryGetValue(pId, out var currentList))
                {
                    if (currentList.Count == 3 &&
                        currentList.Any(r => r.IngredientsID == dummyFlourId && (r.Quantity == 100 || r.Quantity == 1 || r.Quantity == 50)) &&
                        currentList.Any(r => r.IngredientsID == dummyEggId && (r.Quantity == 100 || r.Quantity == 1 || r.Quantity == 50)) &&
                        currentList.Any(r => r.IngredientsID == dummySugarId && (r.Quantity == 100 || r.Quantity == 1 || r.Quantity == 50)))
                    {
                        isDummyFallback = true;
                    }
                }
                else
                {
                    isDummyFallback = true;
                }

                if (isDummyFallback)
                {
                    if (existingByProduct.TryGetValue(pId, out var toRemove))
                    {
                        context.Recipes.RemoveRange(toRemove);
                    }

                    foreach (var item in group)
                    {
                        if (ingredientMap.TryGetValue(item.IngredientName, out var ingId))
                        {
                            context.Recipes.Add(new Recipe
                            {
                                ProductID = pId,
                                IngredientsID = ingId,
                                Quantity = item.Quantity
                            });
                        }
                    }
                }
                else if (existingByProduct.TryGetValue(pId, out var currentItems))
                {
                    var existingIngIds = currentItems.Select(ci => ci.IngredientsID).ToHashSet();
                    foreach (var item in group)
                    {
                        if (ingredientMap.TryGetValue(item.IngredientName, out var ingId) && !existingIngIds.Contains(ingId))
                        {
                            context.Recipes.Add(new Recipe
                            {
                                ProductID = pId,
                                IngredientsID = ingId,
                                Quantity = item.Quantity
                            });
                        }
                    }
                }
            }

            context.SaveChanges();

            var ordersNeedingConfirmedAt = context.Orders
                .Where(o => o.ConfirmedAt == null && OrderStatuses.RevenueEligibleStatuses.Contains(o.Status))
                .ToList();

            if (ordersNeedingConfirmedAt.Count > 0)
            {
                foreach (var order in ordersNeedingConfirmedAt)
                {
                    order.ConfirmedAt = order.OrderDate;
                }

                context.SaveChanges();
            }

            // Chỉ seed đơn hàng demo khi lần đầu khởi tạo database
            // Nếu admin đã xóa tất cả đơn hàng, không seed lại
            if (isFirstRun)
            {
                SeedRecommendationDemoOrders(context);
            }

            Console.WriteLine("Seed dữ liệu hoàn tất!");
        }
        private static void SeedRecommendationDemoOrders(ApplicationDbContext context)
        {
            const string demoEmail = "recommend-demo@sweetcake.local";
            if (context.Orders.Any(o => o.CustomerEmail == demoEmail))
                return;

            var products = context.Products.ToDictionary(p => p.ProductName);
            var orderDate = DateTime.UtcNow.AddDays(-45);

            var baskets = new[]
            {
                new[] { "Bánh kem dâu tây", "Mousse dâu tây", "Bánh quy bơ" },
                new[] { "Bánh kem dâu tây", "Mousse dâu tây", "Bánh bông lan phô mai" },
                new[] { "Bánh kem dâu tây", "Bánh quy bơ", "Bánh quy socola chip" },
                new[] { "Bánh kem dâu tây", "Mousse dâu tây", "Tiramisu truyền thống" },
                new[] { "Bánh kem dâu tây", "Bánh bông lan trứng muối", "Bánh quy bơ" },
                new[] { "Bánh kem socola", "Mousse socola", "Bánh quy socola chip" },
                new[] { "Bánh kem socola", "Mousse socola", "Tiramisu matcha" },
                new[] { "Bánh kem socola", "Bánh quy socola chip", "Bánh quy socola bảy màu" },
                new[] { "Bánh kem socola", "Mousse socola", "Bánh bông lan phô mai" },
                new[] { "Bánh kem vanilla", "Bánh bông lan truyền thống", "Bánh quy bơ" },
                new[] { "Bánh kem vanilla", "Bánh bông lan phô mai", "Bánh mì sandwich" },
                new[] { "Bánh kem việt quất", "Mousse xoài", "Tiramisu Mango" },
                new[] { "Bánh kem việt quất", "Mousse dâu tây", "Bánh quy bơ" },
                new[] { "Bánh bông lan trứng muối", "Bánh mì bơ tỏi", "Bánh mì baguette" },
                new[] { "Bánh bông lan trứng muối", "Bánh quy bơ", "Bánh mì bơ tỏi" },
                new[] { "Bánh bông lan phô mai", "Tiramisu matcha", "Bánh quy socola chip" },
                new[] { "Bánh bông lan truyền thống", "Bánh mì sandwich", "Bánh quy bơ" },
                new[] { "Bánh quy bơ", "Bánh mì baguette", "Bánh mì bơ tỏi" },
                new[] { "Bánh quy socola chip", "Mousse socola", "Tiramisu matcha" },
                new[] { "Bánh quy socola bảy màu", "Bánh kem thần tiên", "Mousse xoài" },
                new[] { "Bánh mì baguette", "Bánh mì sandwich", "Bánh mì bơ tỏi" },
                new[] { "Bánh mì sandwich", "Bánh bông lan truyền thống", "Bánh quy bơ" },
                new[] { "Mousse socola", "Tiramisu matcha", "Bánh quy socola chip" },
                new[] { "Mousse dâu tây", "Bánh kem dâu tây", "Tiramisu truyền thống" },
                new[] { "Mousse xoài", "Tiramisu Mango", "Bánh kem việt quất" },
                new[] { "Tiramisu truyền thống", "Bánh kem dâu tây", "Bánh quy bơ" },
                new[] { "Tiramisu Mango", "Mousse xoài", "Bánh kem việt quất" },
                new[] { "Tiramisu matcha", "Bánh bông lan phô mai", "Mousse socola" },
                new[] { "Bánh kem thần tiên", "Bánh quy socola bảy màu", "Mousse xoài" },
                new[] { "Bánh kem thần tiên", "Bánh kem vanilla", "Bánh quy bơ" },
                new[] { "Bánh kem dâu tây", "Mousse dâu tây", "Bánh quy bơ", "Tiramisu truyền thống" },
                new[] { "Bánh kem socola", "Mousse socola", "Bánh quy socola chip", "Tiramisu matcha" },
                new[] { "Bánh mì baguette", "Bánh mì sandwich", "Bánh mì bơ tỏi", "Bánh bông lan truyền thống" },
                new[] { "Mousse xoài", "Tiramisu Mango", "Bánh kem việt quất", "Bánh quy bơ" },
                new[] { "Bánh bông lan trứng muối", "Bánh quy bơ", "Bánh mì bơ tỏi", "Mousse dâu tây" }
            };

            var orders = new List<Order>();

            for (var i = 0; i < baskets.Length; i++)
            {
                var order = new Order
                {
                    UserId = null,
                    CustomerName = $"Khach demo {i + 1:00}",
                    CustomerEmail = demoEmail,
                    CustomerPhone = $"090000{i + 1:0000}",
                    ShippingAddress = $"Dia chi demo {i + 1}, TP.HCM",
                    IsGuest = true,
                    OrderDate = orderDate.AddDays(i),
                    ConfirmedAt = orderDate.AddDays(i).AddMinutes(20),
                    Status = i % 5 == 0 ? OrderStatuses.Completed : OrderStatuses.Confirmed,
                    InventoryDeducted = true
                };

                foreach (var productName in baskets[i])
                {
                    if (!products.TryGetValue(productName, out var product))
                        continue;

                    var quantity = product.Price < 100000 ? 2 : 1;
                    var price = ProductPricingHelper.GetEffectivePrice(product);

                    order.OrderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = quantity,
                        Price = price,
                        CostPrice = product.CostPrice
                    });
                }

                order.TotalPrice = order.OrderDetails.Sum(d => d.Price * d.Quantity);
                if (order.OrderDetails.Count > 0)
                    orders.Add(order);
            }

            context.Orders.AddRange(orders);
            context.SaveChanges();
        }
    }
}
