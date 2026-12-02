using FlowerShop.Models;
using Microsoft.AspNetCore.Identity;

namespace FlowerShop.Data;

public static class DatabaseSeeder
{
    public static void SeedTestData(AppDbContext context)
    {
        if (!context.Users.Any())
        {
            var admin = new User { Username = "admin" };
            var hasher = new PasswordHasher<User>();
            admin.PasswordHash = hasher.HashPassword(admin, "flowers2026");
            context.Users.Add(admin);
            context.SaveChanges();
        }

        if (context.Products.Any())
            return;

        var start = new DateTime(2026, 10, 1);

        var bouquets = new Category { Name = "Букети", Description = "Готові букети зі зрізаних квітів", CreatedAt = start };
        var roses = new Category { Name = "Троянди", Description = "Усе, де головна квітка — троянда", CreatedAt = start };
        var tulips = new Category { Name = "Тюльпани", Description = "Букети та композиції з тюльпанів", CreatedAt = start };
        var seasonal = new Category { Name = "Сезонні квіти", Description = "Квіти, які бувають лише в певну пору року", CreatedAt = start };
        var boxes = new Category { Name = "Композиції в коробках", Description = "Квіти, складені в декоративну коробку", CreatedAt = start };
        var plants = new Category { Name = "Кімнатні рослини", Description = "Рослини в горщиках для дому", CreatedAt = start };
        context.Categories.AddRange(bouquets, roses, tulips, seasonal, boxes, plants);

        var romashky = new Product
        {
            Name = "Ромашки «Перше побачення»",
            Description = "Надзвичайно милий букетик ромашок",
            Price = 400,
            StockQuantity = 20,
            DiscountPercent = 0,
            ImageUrl = "/images/products/romashky.png",
            CreatedAt = start
        };
        var tulpany = new Product
        {
            Name = "Білі тюльпани «8 березня»",
            Description = "Набір білих тюльпанів з валентинкою",
            Price = 500,
            StockQuantity = 15,
            DiscountPercent = 0,
            ImageUrl = "/images/products/tulpany-bili.png",
            CreatedAt = start
        };
        var troiandy = new Product
        {
            Name = "Червоні троянди «Кохання»",
            Description = "Чарівний букет з 25 троянд та шматочком шоколаду",
            Price = 1000,
            StockQuantity = 10,
            DiscountPercent = 0,
            ImageUrl = "/images/products/troiandy-chervoni.png",
            CreatedAt = start
        };
        var zhorzhyny = new Product
        {
            Name = "Жоржини «Осінні»",
            Description = "Яскравий букет з осіннім настроєм",
            Price = 300,
            StockQuantity = 12,
            DiscountPercent = 10,
            ImageUrl = "/images/products/zhorzhyny.png",
            CreatedAt = start
        };
        var lilii = new Product
        {
            Name = "Лілії «Розкішні»",
            Description = "Надзвичайно ароматний букет лілій",
            Price = 1300,
            StockQuantity = 7,
            DiscountPercent = 0,
            ImageUrl = "/images/products/lilii.png",
            CreatedAt = start
        };
        var pivonii = new Product
        {
            Name = "Півонії «Ніжність»",
            Description = "Букет з 15 рожевих півоній",
            Price = 1500,
            StockQuantity = 6,
            DiscountPercent = 0,
            ImageUrl = "/images/products/pivonii.png",
            CreatedAt = start
        };
        var khryzantemy = new Product
        {
            Name = "Хризантеми «Сонячні»",
            Description = "Кущові жовті хризантеми",
            Price = 450,
            StockQuantity = 18,
            DiscountPercent = 15,
            ImageUrl = "/images/products/khryzantemy.png",
            CreatedAt = start
        };
        var korobka = new Product
        {
            Name = "Троянди в коробці «Рожева мрія»",
            Description = "19 рожевих троянд у капелюшній коробці",
            Price = 1800,
            StockQuantity = 5,
            DiscountPercent = 0,
            ImageUrl = "/images/products/troiandy-korobka.png",
            CreatedAt = start
        };
        var vesna = new Product
        {
            Name = "Композиція «Весняний настрій»",
            Description = "Тюльпани та мімоза в коробці",
            Price = 900,
            StockQuantity = 8,
            DiscountPercent = 0,
            ImageUrl = "/images/products/kompozytsiia-vesna.png",
            CreatedAt = start
        };
        var orkhideia = new Product
        {
            Name = "Орхідея «Фаленопсис»",
            Description = "Біла орхідея в керамічному горщику",
            Price = 850,
            StockQuantity = 9,
            DiscountPercent = 0,
            ImageUrl = "/images/products/orkhideia.png",
            CreatedAt = start
        };
        var hortenziia = new Product
        {
            Name = "Гортензія «Блакитна хмара»",
            Description = "Блакитна гортензія в горщику",
            Price = 700,
            StockQuantity = 4,
            DiscountPercent = 20,
            ImageUrl = "/images/products/hortenziia.png",
            CreatedAt = start
        };
        var polovyi = new Product
        {
            Name = "Букет «Польовий мікс»",
            Description = "Волошки, ромашки та колоски",
            Price = 600,
            StockQuantity = 0,
            DiscountPercent = 0,
            ImageUrl = "/images/products/polovyi-miks.png",
            CreatedAt = start
        };
        context.Products.AddRange(romashky, tulpany, troiandy, zhorzhyny, lilii, pivonii,
                                  khryzantemy, korobka, vesna, orkhideia, hortenziia, polovyi);

        void Link(Product product, params Category[] categories)
        {
            foreach (var category in categories)
                context.ProductCategories.Add(new ProductCategory { Product = product, Category = category });
        }

        Link(romashky, bouquets, seasonal);
        Link(tulpany, bouquets, tulips, seasonal);
        Link(troiandy, bouquets, roses);
        Link(zhorzhyny, bouquets, seasonal);
        Link(lilii, bouquets);
        Link(pivonii, bouquets, seasonal);
        Link(khryzantemy, bouquets, seasonal);
        Link(korobka, roses, boxes);
        Link(vesna, tulips, seasonal, boxes);
        Link(orkhideia, plants);
        Link(hortenziia, plants);
        Link(polovyi, bouquets);

        var petrov = new Customer { LastName = "Петров", FirstName = "Іван", Phone = "+380501175248", Email = "ivan.petrov@gmail.com", CreatedAt = start };
        var sanin = new Customer { LastName = "Санін", FirstName = "Михайло", Phone = "+380502545746", CreatedAt = start };
        var lukevych = new Customer { LastName = "Лукевич", FirstName = "Олена", Phone = "+380503285026", Email = "olena.lukevych@ukr.net", CreatedAt = start };
        var kovalenko = new Customer { LastName = "Коваленко", FirstName = "Анна", Phone = "+380671234567", Email = "anna.kovalenko@gmail.com", CreatedAt = start };
        var shevchuk = new Customer { LastName = "Шевчук", FirstName = "Дмитро", Phone = "+380931112233", CreatedAt = start };
        var bondar = new Customer { LastName = "Бондар", FirstName = "Софія", Phone = "+380665554433", Email = "sofia.bondar@gmail.com", CreatedAt = start };
        var melnyk = new Customer { LastName = "Мельник", FirstName = "Олег", Phone = "+380987776655", CreatedAt = start };
        context.Customers.AddRange(petrov, sanin, lukevych, kovalenko, shevchuk, bondar, melnyk);

        context.Orders.AddRange(
            new Order
            {
                Customer = petrov,
                CreatedAt = new DateTime(2026, 11, 1, 10, 15, 0),
                DeliveryDate = new DateTime(2026, 11, 1, 16, 0, 0),
                DeliveryAddress = "вул. Хрещатик, 10, кв. 5",
                CardText = "З днем народження, кохана!",
                Status = OrderStatus.Delivered,
                OrderItems = { new OrderItem { Product = troiandy, Quantity = 1, UnitPrice = 1000 } }
            },
            new Order
            {
                Customer = sanin,
                CreatedAt = new DateTime(2026, 11, 3, 12, 40, 0),
                DeliveryDate = new DateTime(2026, 11, 3, 18, 0, 0),
                Status = OrderStatus.Delivered,
                OrderItems =
                {
                    new OrderItem { Product = tulpany, Quantity = 1, UnitPrice = 500 },
                    new OrderItem { Product = romashky, Quantity = 1, UnitPrice = 400 }
                }
            },
            new Order
            {
                Customer = lukevych,
                CreatedAt = new DateTime(2026, 11, 5, 9, 30, 0),
                DeliveryDate = new DateTime(2026, 11, 6, 11, 0, 0),
                DeliveryAddress = "просп. Перемоги, 37",
                CardText = "Дякую за все!",
                Status = OrderStatus.Delivered,
                OrderItems = { new OrderItem { Product = lilii, Quantity = 1, UnitPrice = 1300 } }
            },
            new Order
            {
                Customer = petrov,
                CreatedAt = new DateTime(2026, 11, 10, 14, 5, 0),
                DeliveryDate = new DateTime(2026, 11, 25, 10, 0, 0),
                DeliveryAddress = "вул. Хрещатик, 10, кв. 5",
                Status = OrderStatus.InProgress,
                OrderItems = { new OrderItem { Product = zhorzhyny, Quantity = 2, UnitPrice = 270 } }
            },
            new Order
            {
                Customer = kovalenko,
                CreatedAt = new DateTime(2026, 11, 12, 11, 20, 0),
                DeliveryDate = new DateTime(2026, 11, 12, 19, 0, 0),
                DeliveryAddress = "вул. Саксаганського, 120",
                CardText = "Вітаю з новосіллям!",
                Status = OrderStatus.Delivered,
                OrderItems =
                {
                    new OrderItem { Product = korobka, Quantity = 1, UnitPrice = 1800 },
                    new OrderItem { Product = orkhideia, Quantity = 1, UnitPrice = 850 }
                }
            },
            new Order
            {
                Customer = shevchuk,
                CreatedAt = new DateTime(2026, 11, 15, 17, 45, 0),
                Status = OrderStatus.Cancelled,
                OrderItems = { new OrderItem { Product = pivonii, Quantity = 1, UnitPrice = 1500 } }
            },
            new Order
            {
                Customer = bondar,
                CreatedAt = new DateTime(2026, 11, 18, 13, 10, 0),
                DeliveryDate = new DateTime(2026, 11, 18, 17, 30, 0),
                CardText = "Для найкращої мами",
                Status = OrderStatus.Delivered,
                OrderItems =
                {
                    new OrderItem { Product = khryzantemy, Quantity = 3, UnitPrice = 382.50m },
                    new OrderItem { Product = romashky, Quantity = 1, UnitPrice = 400 }
                }
            },
            new Order
            {
                Customer = kovalenko,
                CreatedAt = new DateTime(2026, 11, 20, 16, 0, 0),
                DeliveryDate = new DateTime(2026, 11, 26, 12, 0, 0),
                DeliveryAddress = "вул. Саксаганського, 120",
                Status = OrderStatus.InProgress,
                OrderItems = { new OrderItem { Product = vesna, Quantity = 1, UnitPrice = 900 } }
            },
            new Order
            {
                Customer = sanin,
                CreatedAt = new DateTime(2026, 11, 22, 10, 0, 0),
                DeliveryDate = new DateTime(2026, 11, 28, 15, 0, 0),
                DeliveryAddress = "вул. Велика Васильківська, 55",
                Status = OrderStatus.New,
                OrderItems = { new OrderItem { Product = hortenziia, Quantity = 1, UnitPrice = 560 } }
            },
            new Order
            {
                Customer = lukevych,
                CreatedAt = new DateTime(2026, 11, 23, 19, 25, 0),
                DeliveryDate = new DateTime(2026, 11, 27, 10, 0, 0),
                CardText = "З ювілеєм!",
                Status = OrderStatus.New,
                OrderItems =
                {
                    new OrderItem { Product = troiandy, Quantity = 1, UnitPrice = 1000 },
                    new OrderItem { Product = tulpany, Quantity = 2, UnitPrice = 500 }
                }
            }
        );

        context.SaveChanges();
    }
}