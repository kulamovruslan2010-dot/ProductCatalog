using ProductCatalog.Models;

namespace ProductCatalog.Data;

/// <summary>
/// Наполняет базу демонстрационными данными при первом запуске.
/// </summary>
public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        // Если данные уже есть — ничего не делаем
        if (context.Categories.Any())
        {
            return;
        }

        var electronics = new ProductCategory
        {
            Name = "Электроника",
            Description = "Смартфоны, ноутбуки и другая техника"
        };

        var books = new ProductCategory
        {
            Name = "Книги",
            Description = "Печатные издания"
        };

        var groceries = new ProductCategory
        {
            Name = "Продукты",
            Description = null
        };

        context.Categories.AddRange(electronics, books, groceries);

        context.Products.AddRange(
            new Product
            {
                Name = "Ноутбук Lenovo IdeaPad 5",
                Description = "15,6 дюйма, 16 ГБ ОЗУ, SSD 512 ГБ",
                Price = 64990.00m,
                Category = electronics
            },
            new Product
            {
                Name = "Смартфон Samsung Galaxy A55",
                Description = "8/128 ГБ, синий",
                Price = 34990.00m,
                Category = electronics
            },
            new Product
            {
                Name = "Мастер и Маргарита",
                Description = "М. А. Булгаков",
                Price = 599.00m,
                Category = books
            },
            new Product
            {
                Name = "Гречка, 1 кг",
                Description = null,
                Price = 89.90m,
                Category = groceries
            });

        context.SaveChanges();
    }
}
