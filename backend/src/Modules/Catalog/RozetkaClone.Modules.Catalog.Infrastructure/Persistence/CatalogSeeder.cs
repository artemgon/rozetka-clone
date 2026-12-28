using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Catalog.Domain.Entities;
using RozetkaClone.Modules.Catalog.Domain.Enums;

namespace RozetkaClone.Modules.Catalog.Infrastructure.Persistence;

public static class CatalogSeeder
{
    public static async Task SeedAsync(CatalogDbContext context)
    {
        // Якщо категорії вже є — не дублюємо
        if (await context.Categories.AnyAsync())
            return;

        // 1. Бренди
        var apple = new Brand { Name = "Apple", Description = "Apple Inc." };
        var samsung = new Brand { Name = "Samsung", Description = "Samsung Electronics" };
        var xiaomi = new Brand { Name = "Xiaomi", Description = "Xiaomi Corporation" };

        context.Brands.AddRange(apple, samsung, xiaomi);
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

        // 3. Підкатегорії для "Смартфони та електроніка"
        var phones = new Category
        {
            Name = "Телефони",
            NameEn = "Phones",
            ParentCategoryId = smartphones.Id,
            ImageUrl = "/uploads/categories/phones.png"
        };
        var phoneAccessories = new Category
        {
            Name = "Аксесуари до телефонів",
            NameEn = "Phone Accessories",
            ParentCategoryId = smartphones.Id
        };
        var tvs = new Category
        {
            Name = "Телевізори",
            NameEn = "TVs",
            ParentCategoryId = smartphones.Id
        };
        var photoVideo = new Category
        {
            Name = "Фото та відео",
            NameEn = "Photo & Video",
            ParentCategoryId = smartphones.Id
        };
        var wearables = new Category
        {
            Name = "Портативна електроніка",
            NameEn = "Wearables",
            ParentCategoryId = smartphones.Id
        };
        var audio = new Category
        {
            Name = "Аудіотехніка",
            NameEn = "Audio",
            ParentCategoryId = smartphones.Id
        };

        context.Categories.AddRange(phones, phoneAccessories, tvs, photoVideo, wearables, audio);
        await context.SaveChangesAsync();

        // 4. Тестовий товар із фото з wwwroot/uploads/products/
        var iphone = new Product
        {
            Name = "Apple iPhone 15 128 GB Black",
            NameEn = "Apple iPhone 15 128 GB Black",
            Description = "Смартфон Apple iPhone 15 з дисплеєм Super Retina XDR 6.1\" та камерою 48 МП.",
            DescriptionEn = "Apple iPhone 15 smartphone with 6.1\" Super Retina XDR display and 48 MP camera.",
            Sku = "APL-IP15-128-BLK",
            Price = 29999m,
            OldPrice = 34999m,
            StockQuantity = 15,
            Status = ProductStatus.Active,
            AverageRating = 4.8,
            ReviewsCount = 124,
            SalesCount = 85,
            IsFeatured = true,
            BrandId = apple.Id,
            CategoryId = phones.Id,
            AttributesJson = """{"memory":"128 GB","color":"Black","screen":"6.1\""}""",
            Images =
            [
                new ProductImage
                {
                    ImageUrl = "/uploads/products/iphone-15-black.png",
                    IsMain = true,
                    DisplayOrder = 1
                }
            ]
        };

        context.Products.Add(iphone);
        await context.SaveChangesAsync();
    }
}