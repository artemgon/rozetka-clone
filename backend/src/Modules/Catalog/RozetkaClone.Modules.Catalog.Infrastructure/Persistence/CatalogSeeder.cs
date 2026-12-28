using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Catalog.Domain.Entities;
using RozetkaClone.Modules.Catalog.Domain.Enums;

namespace RozetkaClone.Modules.Catalog.Infrastructure.Persistence;

public static class CatalogSeeder
{
    public static async Task SeedAsync(CatalogDbContext context)
    {
        if (await context.Categories.AnyAsync())
            return;

        // 1. Бренди
        var apple = new Brand { Name = "Apple", Description = "Apple Inc." };
        var samsung = new Brand { Name = "Samsung", Description = "Samsung Electronics" };
        var xiaomi = new Brand { Name = "Xiaomi", Description = "Xiaomi Corporation" };
        var sony = new Brand { Name = "Sony", Description = "Sony Corporation" };
        var ecoflow = new Brand { Name = "EcoFlow", Description = "EcoFlow Inc." };
        var lg = new Brand { Name = "LG", Description = "LG Electronics" };
        var motorola = new Brand { Name = "Motorola", Description = "Motorola Mobility" };
        var zte = new Brand { Name = "ZTE / nubia", Description = "ZTE Corporation" };

        context.Brands.AddRange(apple, samsung, xiaomi, sony, ecoflow, lg, motorola, zte);
        await context.SaveChangesAsync();

        // 2. Головні категорії (8 шт.)
        var energy = new Category { Name = "Енергонезалежність", NameEn = "Energy Independence" };
        var computers = new Category { Name = "Ноутбуки та комп'ютери", NameEn = "Laptops & Computers" };
        var smartphones = new Category { Name = "Смартфони та електроніка", NameEn = "Smartphones & Electronics" };
        var gaming = new Category { Name = "Товари для геймерів", NameEn = "Gaming" };
        var appliances = new Category { Name = "Побутова техніка", NameEn = "Home Appliances" };
        var home = new Category { Name = "Товари для дому", NameEn = "Home Goods" };
        var sport = new Category { Name = "Спорт і захоплення", NameEn = "Sports & Hobbies" };
        var clothing = new Category { Name = "Одяг та прикраси", NameEn = "Clothing & Accessories" };

        context.Categories.AddRange(
            energy, computers, smartphones, gaming, appliances, home, sport, clothing
        );
        await context.SaveChangesAsync();

        // 3. Підкатегорії для всіх 8 категорій (+ збережені фото)
        var powerStations = new Category { Name = "Зарядні станції", NameEn = "Power Stations", ParentCategoryId = energy.Id };

        var laptops = new Category { Name = "Ноутбуки", NameEn = "Laptops", ParentCategoryId = computers.Id, ImageUrl = "/uploads/categories/laptops.png" };
        var tablets = new Category { Name = "Планшети", NameEn = "Tablets", ParentCategoryId = computers.Id, ImageUrl = "/uploads/categories/tablets.png" };

        var phones = new Category { Name = "Телефони", NameEn = "Phones", ParentCategoryId = smartphones.Id, ImageUrl = "/uploads/categories/phones.png" };
        var tvs = new Category { Name = "Телевізори", NameEn = "TVs", ParentCategoryId = smartphones.Id, ImageUrl = "/uploads/categories/tvs.png" };
        var wearables = new Category { Name = "Портативна електроніка", NameEn = "Wearables", ParentCategoryId = smartphones.Id, ImageUrl = "/uploads/categories/wearables.png" };
        var audio = new Category { Name = "Аудіотехніка", NameEn = "Audio", ParentCategoryId = smartphones.Id, ImageUrl = "/uploads/categories/audio.png" };

        var playstation = new Category { Name = "PlayStation", NameEn = "PlayStation", ParentCategoryId = gaming.Id };
        var gamingMonitors = new Category { Name = "Ігрові монітори", NameEn = "Gaming Monitors", ParentCategoryId = gaming.Id };

        var cleaning = new Category { Name = "Догляд та прибирання", NameEn = "Cleaning & Care", ParentCategoryId = appliances.Id };

        var subCategories = new List<Category>
        {
            // Енергонезалежність
            powerStations,
            new() { Name = "Джерела безперебійного живлення", NameEn = "UPS", ParentCategoryId = energy.Id },
            new() { Name = "Повербанки", NameEn = "Power Banks", ParentCategoryId = energy.Id },
            new() { Name = "Маршрутизатори", NameEn = "Routers", ParentCategoryId = energy.Id },
            new() { Name = "Кабелі та адаптери", NameEn = "Cables & Adapters", ParentCategoryId = energy.Id },
            new() { Name = "Генератори", NameEn = "Generators", ParentCategoryId = energy.Id },
            new() { Name = "Акумулятори та батарейки", NameEn = "Batteries", ParentCategoryId = energy.Id },
            new() { Name = "Освітлення", NameEn = "Lighting", ParentCategoryId = energy.Id },

            // Ноутбуки та комп'ютери
            laptops,
            tablets,
            new() { Name = "Комп'ютери", NameEn = "Computers", ParentCategoryId = computers.Id, ImageUrl = "/uploads/categories/computers.png" },
            new() { Name = "Монітори", NameEn = "Monitors", ParentCategoryId = computers.Id, ImageUrl = "/uploads/categories/monitors.png" },
            new() { Name = "Комплектуючі", NameEn = "PC Components", ParentCategoryId = computers.Id, ImageUrl = "/uploads/categories/components.png" },
            new() { Name = "Аксесуари для ноутбуків і ПК", NameEn = "PC Accessories", ParentCategoryId = computers.Id, ImageUrl = "/uploads/categories/pc-accessories.png?v=2" },

            // Смартфони та електроніка
            phones,
            new() { Name = "Аксесуари до телефонів", NameEn = "Phone Accessories", ParentCategoryId = smartphones.Id, ImageUrl = "/uploads/categories/phone-accessories.png" },
            tvs,
            new() { Name = "Фото та відео", NameEn = "Photo & Video", ParentCategoryId = smartphones.Id, ImageUrl = "/uploads/categories/photo-video.png" },
            wearables,
            audio,

            // Товари для геймерів
            playstation,
            new() { Name = "Ігрові ноутбуки", NameEn = "Gaming Laptops", ParentCategoryId = gaming.Id },
            new() { Name = "Ігрові комп'ютери", NameEn = "Gaming PCs", ParentCategoryId = gaming.Id },
            gamingMonitors,
            new() { Name = "Комплектуючі для геймерів", NameEn = "Gaming Components", ParentCategoryId = gaming.Id },
            new() { Name = "Ігрова периферія", NameEn = "Gaming Peripherals", ParentCategoryId = gaming.Id },

            // Побутова техніка
            new() { Name = "Велика побутова техніка", NameEn = "Large Appliances", ParentCategoryId = appliances.Id },
            cleaning,
            new() { Name = "Кліматична техніка", NameEn = "Climate Control", ParentCategoryId = appliances.Id },
            new() { Name = "Краса і здоров'я", NameEn = "Beauty & Health", ParentCategoryId = appliances.Id },
            new() { Name = "Кухня", NameEn = "Kitchen", ParentCategoryId = appliances.Id },

            // Товари для дому
            new() { Name = "Меблі", NameEn = "Furniture", ParentCategoryId = home.Id },
            new() { Name = "Домашній текстиль", NameEn = "Home Textiles", ParentCategoryId = home.Id },
            new() { Name = "Система охорони і безпеки", NameEn = "Security Systems", ParentCategoryId = home.Id },
            new() { Name = "Посуд", NameEn = "Tableware", ParentCategoryId = home.Id },
            new() { Name = "Інвентар для дому та офісу", NameEn = "Home & Office Supplies", ParentCategoryId = home.Id },
            new() { Name = "Господарські товари", NameEn = "Household Goods", ParentCategoryId = home.Id },
            new() { Name = "Побутова хімія", NameEn = "Household Chemicals", ParentCategoryId = home.Id },
            new() { Name = "Освітлення", NameEn = "Lighting", ParentCategoryId = home.Id },
            new() { Name = "Годинники", NameEn = "Clocks", ParentCategoryId = home.Id },

            // Спорт і захоплення
            new() { Name = "Тренажери та спортивне обладнання", NameEn = "Fitness Equipment", ParentCategoryId = sport.Id },
            new() { Name = "Фітнес та аеробіка", NameEn = "Fitness & Aerobics", ParentCategoryId = sport.Id },
            new() { Name = "Спортивні аксесуари", NameEn = "Sports Accessories", ParentCategoryId = sport.Id },
            new() { Name = "БАДи", NameEn = "Supplements", ParentCategoryId = sport.Id },
            new() { Name = "Велосипеди та аксесуари", NameEn = "Bicycles & Accessories", ParentCategoryId = sport.Id },
            new() { Name = "Електротранспорт", NameEn = "Electric Transport", ParentCategoryId = sport.Id },
            new() { Name = "Ігрові види спорту", NameEn = "Team Sports", ParentCategoryId = sport.Id },
            new() { Name = "Бокс і єдиноборства", NameEn = "Boxing & Martial Arts", ParentCategoryId = sport.Id },
            new() { Name = "Басейн і аквафітнес", NameEn = "Swimming & Aquafitness", ParentCategoryId = sport.Id },
            new() { Name = "Туризм і кемпінг", NameEn = "Tourism & Camping", ParentCategoryId = sport.Id },
            new() { Name = "Риболовля", NameEn = "Fishing", ParentCategoryId = sport.Id },
            new() { Name = "Музичні інструменти", NameEn = "Musical Instruments", ParentCategoryId = sport.Id },

            // Одяг та прикраси
            new() { Name = "Одяг для жінок", NameEn = "Women's Clothing", ParentCategoryId = clothing.Id },
            new() { Name = "Одяг для чоловіків", NameEn = "Men's Clothing", ParentCategoryId = clothing.Id },
            new() { Name = "Дитячий одяг", NameEn = "Kids' Clothing", ParentCategoryId = clothing.Id },
            new() { Name = "Жіноче взуття", NameEn = "Women's Shoes", ParentCategoryId = clothing.Id },
            new() { Name = "Чоловіче взуття", NameEn = "Men's Shoes", ParentCategoryId = clothing.Id },
            new() { Name = "Дитяче взуття", NameEn = "Kids' Shoes", ParentCategoryId = clothing.Id },
            new() { Name = "Аксесуари для жінок", NameEn = "Women's Accessories", ParentCategoryId = clothing.Id },
            new() { Name = "Аксесуари для чоловіків", NameEn = "Men's Accessories", ParentCategoryId = clothing.Id },
            new() { Name = "Аксесуари для дітей", NameEn = "Kids' Accessories", ParentCategoryId = clothing.Id },
        };

        context.Categories.AddRange(subCategories);
        await context.SaveChangesAsync();

        // 4. 32 товари (12 для головної + 20 телефонів у папці /uploads/products/phones/)
        var products = new List<Product>
        {
            // === Популярні товари (4 шт.) ===
            new()
            {
                Name = "Apple iPhone 15 128 GB Black",
                NameEn = "Apple iPhone 15 128 GB Black",
                Description = "Смартфон Apple iPhone 15 з дисплеєм Super Retina XDR 6.1\" та камерою 48 МП.",
                DescriptionEn = "Apple iPhone 15 smartphone with 6.1\" Super Retina XDR display and 48 MP camera.",
                Sku = "APL-IP15-128-BLK",
                Price = 29999m,
                OldPrice = null,
                StockQuantity = 15,
                Status = ProductStatus.Active,
                AverageRating = 4.8,
                ReviewsCount = 124,
                SalesCount = 240,
                IsFeatured = false,
                BrandId = apple.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/iphone-15-black.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Apple MacBook Air 13\" M3",
                NameEn = "Apple MacBook Air 13\" M3",
                Description = "Тонкий і потужний ноутбук з чипом Apple M3 та до 18 годин автономності.",
                DescriptionEn = "Thin and powerful laptop with Apple M3 chip and up to 18 hours of battery life.",
                Sku = "APL-MBA13-M3",
                Price = 49999m,
                OldPrice = null,
                StockQuantity = 10,
                Status = ProductStatus.Active,
                AverageRating = 4.9,
                ReviewsCount = 87,
                SalesCount = 195,
                IsFeatured = false,
                BrandId = apple.Id,
                CategoryId = laptops.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/macbook-air-m3.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Sony PlayStation 5 Slim",
                NameEn = "Sony PlayStation 5 Slim",
                Description = "Ігрова консоль нового покоління у компактному корпусі з SSD на 1 ТБ.",
                DescriptionEn = "Next-gen gaming console in a compact design with 1 TB SSD.",
                Sku = "SNY-PS5-SLIM",
                Price = 22999m,
                OldPrice = null,
                StockQuantity = 12,
                Status = ProductStatus.Active,
                AverageRating = 4.9,
                ReviewsCount = 210,
                SalesCount = 180,
                IsFeatured = false,
                BrandId = sony.Id,
                CategoryId = playstation.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/ps5-slim.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Apple AirPods Pro 2",
                NameEn = "Apple AirPods Pro 2",
                Description = "Бездротові навушники з активним шумопоглинанням та кейсом USB-C.",
                DescriptionEn = "Wireless earbuds with active noise cancellation and USB-C charging case.",
                Sku = "APL-APP2-USBC",
                Price = 10499m,
                OldPrice = null,
                StockQuantity = 30,
                Status = ProductStatus.Active,
                AverageRating = 4.8,
                ReviewsCount = 312,
                SalesCount = 290,
                IsFeatured = false,
                BrandId = apple.Id,
                CategoryId = audio.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/airpods-pro-2.png", IsMain = true, DisplayOrder = 1 }]
            },

            // === Рекомендовані товари (4 шт.) ===
            new()
            {
                Name = "Apple Watch Series 9",
                NameEn = "Apple Watch Series 9",
                Description = "Смарт-годинник із чипом S9 SiP та яскравим дисплеєм Always-On.",
                DescriptionEn = "Smartwatch with S9 SiP chip and bright Always-On display.",
                Sku = "APL-AW9-45",
                Price = 16999m,
                OldPrice = null,
                StockQuantity = 14,
                Status = ProductStatus.Active,
                AverageRating = 4.8,
                ReviewsCount = 65,
                SalesCount = 95,
                IsFeatured = true,
                BrandId = apple.Id,
                CategoryId = wearables.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/apple-watch-s9.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Apple iPad Air 11\" M2",
                NameEn = "Apple iPad Air 11\" M2",
                Description = "Легкий планшет із дисплеєм Liquid Retina та чипом Apple M2.",
                DescriptionEn = "Lightweight tablet with Liquid Retina display and Apple M2 chip.",
                Sku = "APL-IPADAIR-M2",
                Price = 27999m,
                OldPrice = null,
                StockQuantity = 9,
                Status = ProductStatus.Active,
                AverageRating = 4.9,
                ReviewsCount = 48,
                SalesCount = 72,
                IsFeatured = true,
                BrandId = apple.Id,
                CategoryId = tablets.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/ipad-air-m2.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "EcoFlow RIVER 2",
                NameEn = "EcoFlow RIVER 2",
                Description = "Портативна зарядна станція на 256 Вт·год із швидким заряджанням за 60 хв.",
                DescriptionEn = "Portable 256 Wh power station with 60-minute fast charging.",
                Sku = "ECF-RIVER2",
                Price = 11999m,
                OldPrice = null,
                StockQuantity = 18,
                Status = ProductStatus.Active,
                AverageRating = 4.7,
                ReviewsCount = 132,
                SalesCount = 110,
                IsFeatured = true,
                BrandId = ecoflow.Id,
                CategoryId = powerStations.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/ecoflow-river-2.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Samsung Galaxy S24 Ultra",
                NameEn = "Samsung Galaxy S24 Ultra",
                Description = "Флагманський смартфон із титановим корпусом, стилусом S Pen та камерою 200 МП.",
                DescriptionEn = "Flagship smartphone with titanium frame, S Pen, and 200 MP camera.",
                Sku = "SAM-S24U-256",
                Price = 46999m,
                OldPrice = null,
                StockQuantity = 11,
                Status = ProductStatus.Active,
                AverageRating = 4.9,
                ReviewsCount = 156,
                SalesCount = 130,
                IsFeatured = true,
                BrandId = samsung.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/samsung-s24-ultra.png", IsMain = true, DisplayOrder = 1 }]
            },

            // === Вигідні пропозиції (4 шт. зі знижками) ===
            new()
            {
                Name = "Samsung 55\" Crystal UHD 4K",
                NameEn = "Samsung 55\" Crystal UHD 4K",
                Description = "Телевізор із діагоналлю 55\", роздільною здатністю 4K та Smart TV.",
                DescriptionEn = "55\" 4K UHD Smart TV with vibrant Crystal Display.",
                Sku = "SAM-TV55-CUHD",
                Price = 18999m,
                OldPrice = 22999m,
                StockQuantity = 7,
                Status = ProductStatus.Active,
                AverageRating = 4.7,
                ReviewsCount = 94,
                SalesCount = 64,
                IsFeatured = false,
                BrandId = samsung.Id,
                CategoryId = tvs.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/samsung-tv-55.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Sony WH-1000XM5",
                NameEn = "Sony WH-1000XM5",
                Description = "Повнорозмірні навушники з найкращим у класі активним шумопоглинанням.",
                DescriptionEn = "Over-ear headphones with industry-leading active noise cancellation.",
                Sku = "SNY-WH1000XM5",
                Price = 13999m,
                OldPrice = 16999m,
                StockQuantity = 16,
                Status = ProductStatus.Active,
                AverageRating = 4.9,
                ReviewsCount = 143,
                SalesCount = 88,
                IsFeatured = false,
                BrandId = sony.Id,
                CategoryId = audio.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/sony-wh1000xm5.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "LG UltraGear 27\" 144Hz",
                NameEn = "LG UltraGear 27\" 144Hz",
                Description = "Ігровий IPS-монітор 27\" із частотою оновлення 144 Гц та відгуком 1 мс.",
                DescriptionEn = "27\" IPS gaming monitor with 144Hz refresh rate and 1ms response time.",
                Sku = "LG-UG27-144",
                Price = 8999m,
                OldPrice = 11499m,
                StockQuantity = 13,
                Status = ProductStatus.Active,
                AverageRating = 4.8,
                ReviewsCount = 76,
                SalesCount = 59,
                IsFeatured = false,
                BrandId = lg.Id,
                CategoryId = gamingMonitors.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/lg-monitor-27.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Xiaomi Robot Vacuum S10",
                NameEn = "Xiaomi Robot Vacuum S10",
                Description = "Робот-пилосос із лазерною навігацією LDS та вологим прибиранням.",
                DescriptionEn = "Robot vacuum cleaner with LDS laser navigation and mopping function.",
                Sku = "XIA-RVS10",
                Price = 7499m,
                OldPrice = 9299m,
                StockQuantity = 20,
                Status = ProductStatus.Active,
                AverageRating = 4.6,
                ReviewsCount = 118,
                SalesCount = 104,
                IsFeatured = false,
                BrandId = xiaomi.Id,
                CategoryId = cleaning.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/xiaomi-vacuum.png", IsMain = true, DisplayOrder = 1 }]
            },

            // === Каталог телефонів: Apple (4 шт.) ===
            new()
            {
                Name = "Apple iPhone 13 128 GB Starlight",
                NameEn = "Apple iPhone 13 128 GB Starlight",
                Description = "Смартфон Apple iPhone 13 з дисплеєм Super Retina XDR 6.1\" та чипом A15 Bionic.",
                DescriptionEn = "Apple iPhone 13 smartphone with 6.1\" Super Retina XDR display and A15 Bionic chip.",
                Sku = "APL-IP13-128-STL",
                Price = 24999m,
                OldPrice = 27999m,
                StockQuantity = 18,
                Status = ProductStatus.Active,
                AverageRating = 4.8,
                ReviewsCount = 215,
                SalesCount = 190,
                IsFeatured = false,
                BrandId = apple.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/iphone/iphone-13-128-starlight.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Apple iPhone 14 128 GB Midnight",
                NameEn = "Apple iPhone 14 128 GB Midnight",
                Description = "Смартфон Apple iPhone 14 із покращеною подвійною камерою та режимом Action Mode.",
                DescriptionEn = "Apple iPhone 14 smartphone with improved dual camera and Action Mode.",
                Sku = "APL-IP14-128-MDN",
                Price = 28999m,
                OldPrice = null,
                StockQuantity = 14,
                Status = ProductStatus.Active,
                AverageRating = 4.8,
                ReviewsCount = 142,
                SalesCount = 160,
                IsFeatured = false,
                BrandId = apple.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/iphone/iphone-14-128-midnightavif.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Apple iPhone 15 128 GB Pink",
                NameEn = "Apple iPhone 15 128 GB Pink",
                Description = "Смартфон Apple iPhone 15 із Dynamic Island, USB-C та камерою 48 МП.",
                DescriptionEn = "Apple iPhone 15 smartphone with Dynamic Island, USB-C, and 48 MP camera.",
                Sku = "APL-IP15-128-PNK",
                Price = 32999m,
                OldPrice = 35999m,
                StockQuantity = 11,
                Status = ProductStatus.Active,
                AverageRating = 4.9,
                ReviewsCount = 98,
                SalesCount = 145,
                IsFeatured = false,
                BrandId = apple.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/iphone/iphone-15-128-pink.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Apple iPhone 15 Pro 128 GB Titanium",
                NameEn = "Apple iPhone 15 Pro 128 GB Titanium",
                Description = "Титановий корпус, чип A17 Pro та професійна система камер Pro.",
                DescriptionEn = "Titanium design, A17 Pro chip, and Pro camera system.",
                Sku = "APL-IP15P-128-TIT",
                Price = 44999m,
                OldPrice = null,
                StockQuantity = 7,
                Status = ProductStatus.Active,
                AverageRating = 4.9,
                ReviewsCount = 174,
                SalesCount = 210,
                IsFeatured = false,
                BrandId = apple.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/iphone/iphone-15-pro-128-titanium.png", IsMain = true, DisplayOrder = 1 }]
            },

            // === Каталог телефонів: Motorola (4 шт.) ===
            new()
            {
                Name = "Motorola Moto G86 Power 5G",
                NameEn = "Motorola Moto G86 Power 5G",
                Description = "Витривалий смартфон із потужним акумулятором та підтримкою мереж 5G.",
                DescriptionEn = "Long-lasting smartphone with a large battery and 5G support.",
                Sku = "MOT-G86P-5G",
                Price = 11999m,
                OldPrice = 13499m,
                StockQuantity = 22,
                Status = ProductStatus.Active,
                AverageRating = 4.6,
                ReviewsCount = 63,
                SalesCount = 85,
                IsFeatured = false,
                BrandId = motorola.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/motorola/moto-g86-power-5g.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Motorola Moto G87",
                NameEn = "Motorola Moto G87",
                Description = "Збалансований смартфон із плавним AMOLED-дисплеєм та стереозвуком.",
                DescriptionEn = "Balanced smartphone with smooth AMOLED display and stereo speakers.",
                Sku = "MOT-G87",
                Price = 13999m,
                OldPrice = null,
                StockQuantity = 16,
                Status = ProductStatus.Active,
                AverageRating = 4.7,
                ReviewsCount = 41,
                SalesCount = 54,
                IsFeatured = false,
                BrandId = motorola.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/motorola/moto-g87.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Motorola Edge 70 Pro Global",
                NameEn = "Motorola Edge 70 Pro Global",
                Description = "Флагманська серія Edge із надшвидкою зарядкою та вигнутим дисплеєм.",
                DescriptionEn = "Flagship Edge series with ultra-fast charging and curved display.",
                Sku = "MOT-EDG70P",
                Price = 26999m,
                OldPrice = 29999m,
                StockQuantity = 9,
                Status = ProductStatus.Active,
                AverageRating = 4.8,
                ReviewsCount = 52,
                SalesCount = 67,
                IsFeatured = false,
                BrandId = motorola.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/motorola/moto-global-edge-70-pro.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Motorola Signature 27",
                NameEn = "Motorola Signature 27",
                Description = "Стильний смартфон преміум-дизайну з оптичною стабілізацією камери.",
                DescriptionEn = "Stylish premium-design smartphone with optical image stabilization.",
                Sku = "MOT-SIG27",
                Price = 21999m,
                OldPrice = null,
                StockQuantity = 0,
                Status = ProductStatus.Active,
                AverageRating = 4.7,
                ReviewsCount = 29,
                SalesCount = 40,
                IsFeatured = false,
                BrandId = motorola.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/motorola/motorola-signature-27.png", IsMain = true, DisplayOrder = 1 }]
            },

            // === Каталог телефонів: Samsung (4 шт.) ===
            new()
            {
                Name = "Samsung Galaxy A57 5G",
                NameEn = "Samsung Galaxy A57 5G",
                Description = "Середньобюджетний хіт із захистом IP67 та яскравим Super AMOLED екраном.",
                DescriptionEn = "Popular mid-range smartphone with IP67 rating and bright Super AMOLED screen.",
                Sku = "SAM-A57-5G",
                Price = 17999m,
                OldPrice = 19999m,
                StockQuantity = 25,
                Status = ProductStatus.Active,
                AverageRating = 4.7,
                ReviewsCount = 112,
                SalesCount = 175,
                IsFeatured = false,
                BrandId = samsung.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/samsung/galaxy-a57-5g.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Samsung Galaxy S25 FE",
                NameEn = "Samsung Galaxy S25 FE",
                Description = "Флагманські функції серії Galaxy S за доступнішою ціною.",
                DescriptionEn = "Flagship Galaxy S features at a more accessible price.",
                Sku = "SAM-S25-FE",
                Price = 29999m,
                OldPrice = null,
                StockQuantity = 13,
                Status = ProductStatus.Active,
                AverageRating = 4.8,
                ReviewsCount = 84,
                SalesCount = 120,
                IsFeatured = false,
                BrandId = samsung.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/samsung/galaxy-s25-fe.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Samsung Galaxy S26 Ultra",
                NameEn = "Samsung Galaxy S26 Ultra",
                Description = "Ультрафлагман із вбудованим стилусом S Pen та професійним зумом.",
                DescriptionEn = "Ultra flagship with built-in S Pen and pro-grade zoom camera.",
                Sku = "SAM-S26U",
                Price = 54999m,
                OldPrice = 58999m,
                StockQuantity = 8,
                Status = ProductStatus.Active,
                AverageRating = 4.9,
                ReviewsCount = 136,
                SalesCount = 150,
                IsFeatured = false,
                BrandId = samsung.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/samsung/galaxy-s26-ultra.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Samsung Galaxy Z Fold 8 Ultra",
                NameEn = "Samsung Galaxy Z Fold 8 Ultra",
                Description = "Складаний смартфон-планшет із великим гнучким дисплеєм для багатозадачності.",
                DescriptionEn = "Foldable smartphone-tablet with a large flexible display for multitasking.",
                Sku = "SAM-ZF8U",
                Price = 74999m,
                OldPrice = null,
                StockQuantity = 4,
                Status = ProductStatus.Active,
                AverageRating = 4.9,
                ReviewsCount = 44,
                SalesCount = 38,
                IsFeatured = false,
                BrandId = samsung.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/samsung/galaxy-z-fold-8-ultra.png", IsMain = true, DisplayOrder = 1 }]
            },

            // === Каталог телефонів: Xiaomi / POCO (4 шт.) ===
            new()
            {
                Name = "POCO F8 Ultra",
                NameEn = "POCO F8 Ultra",
                Description = "Ігровий флагман із топовим процесором та надшвидким дисплеєм 120 Гц.",
                DescriptionEn = "Gaming flagship with top-tier processor and ultra-fast 120Hz display.",
                Sku = "XIA-POCOF8U",
                Price = 24999m,
                OldPrice = 27499m,
                StockQuantity = 15,
                Status = ProductStatus.Active,
                AverageRating = 4.8,
                ReviewsCount = 91,
                SalesCount = 115,
                IsFeatured = false,
                BrandId = xiaomi.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/xiaomi/poco-f8-ultra.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "POCO X8 Pro Max",
                NameEn = "POCO X8 Pro Max",
                Description = "Максимальна продуктивність у своєму класі з великим акумулятором.",
                DescriptionEn = "Class-leading performance paired with a massive battery.",
                Sku = "XIA-POCOX8PM",
                Price = 16999m,
                OldPrice = null,
                StockQuantity = 20,
                Status = ProductStatus.Active,
                AverageRating = 4.7,
                ReviewsCount = 77,
                SalesCount = 132,
                IsFeatured = false,
                BrandId = xiaomi.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/xiaomi/poco-x8-pro-max.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Xiaomi 18 Pro Max",
                NameEn = "Xiaomi 18 Pro Max",
                Description = "Преміальний смартфон із камерою Leica та турбо-зарядкою.",
                DescriptionEn = "Premium smartphone featuring Leica optics and turbo charging.",
                Sku = "XIA-18PM",
                Price = 42999m,
                OldPrice = 46999m,
                StockQuantity = 6,
                Status = ProductStatus.Active,
                AverageRating = 4.8,
                ReviewsCount = 68,
                SalesCount = 89,
                IsFeatured = false,
                BrandId = xiaomi.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/xiaomi/xiaomi-18-pro-max.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "Xiaomi Redmi Note 15",
                NameEn = "Xiaomi Redmi Note 15",
                Description = "Доступний хіт із камерою високої роздільності та відмінною автономністю.",
                DescriptionEn = "Affordable bestseller with high-res camera and great battery life.",
                Sku = "XIA-RN15",
                Price = 9999m,
                OldPrice = null,
                StockQuantity = 34,
                Status = ProductStatus.Active,
                AverageRating = 4.6,
                ReviewsCount = 189,
                SalesCount = 260,
                IsFeatured = false,
                BrandId = xiaomi.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/xiaomi/xiaomi-redmi-note-15.png", IsMain = true, DisplayOrder = 1 }]
            },

            // === Каталог телефонів: ZTE / nubia (4 шт.) ===
            new()
            {
                Name = "nubia Neo 5 GT",
                NameEn = "nubia Neo 5 GT",
                Description = "Геймерський смартфон із тригерами, яскравим дизайном та швидким екраном.",
                DescriptionEn = "Gaming smartphone with shoulder triggers, bold design, and fast screen.",
                Sku = "ZTE-NEO5GT",
                Price = 12499m,
                OldPrice = 14299m,
                StockQuantity = 12,
                Status = ProductStatus.Active,
                AverageRating = 4.6,
                ReviewsCount = 35,
                SalesCount = 48,
                IsFeatured = false,
                BrandId = zte.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/zte/nubia-neo-5-gt.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "nubia Neo 5 Max",
                NameEn = "nubia Neo 5 Max",
                Description = "Великий екран і потужна система охолодження для тривалих ігрових сесій.",
                DescriptionEn = "Large screen and robust cooling system for long gaming sessions.",
                Sku = "ZTE-NEO5MAX",
                Price = 14999m,
                OldPrice = null,
                StockQuantity = 10,
                Status = ProductStatus.Active,
                AverageRating = 4.7,
                ReviewsCount = 28,
                SalesCount = 41,
                IsFeatured = false,
                BrandId = zte.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/zte/nubia-neo-5-max.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "nubia Red Magic 11 Pro",
                NameEn = "nubia Red Magic 11 Pro",
                Description = "Професійний ігровий монстр із вбудованим кулером та флагманським чипсетом.",
                DescriptionEn = "Pro gaming powerhouse with built-in cooling fan and flagship chipset.",
                Sku = "ZTE-RM11P",
                Price = 36999m,
                OldPrice = 39999m,
                StockQuantity = 5,
                Status = ProductStatus.Active,
                AverageRating = 4.9,
                ReviewsCount = 57,
                SalesCount = 62,
                IsFeatured = false,
                BrandId = zte.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/zte/nubia-red-magic-11-pro.png", IsMain = true, DisplayOrder = 1 }]
            },
            new()
            {
                Name = "nubia Z80 Ultra",
                NameEn = "nubia Z80 Ultra",
                Description = "Флагман із безрамковим дисплеєм, підекранною камерою та топовою оптикою.",
                DescriptionEn = "Flagship with bezel-less display, under-display camera, and pro optics.",
                Sku = "ZTE-Z80U",
                Price = 38999m,
                OldPrice = null,
                StockQuantity = 0,
                Status = ProductStatus.Active,
                AverageRating = 4.8,
                ReviewsCount = 46,
                SalesCount = 53,
                IsFeatured = false,
                BrandId = zte.Id,
                CategoryId = phones.Id,
                Images = [new ProductImage { ImageUrl = "/uploads/products/phones/zte/nubia-z80-ultra-front.png", IsMain = true, DisplayOrder = 1 }]
            }
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync();
    }
}