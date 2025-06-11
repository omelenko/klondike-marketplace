using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Marketplace.Infrastructure.Persistence.Seeders;

class CategorySeeder
{
    private readonly MarketplaceDbContext _context;
    private readonly ILogger<CategorySeeder> _logger;

    public CategorySeeder(
        MarketplaceDbContext context,
        ILogger<CategorySeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Category>> SeedCategoriesAsync(int count = 14, CancellationToken cancellationToken = default)
    {
        try
        {
            try
            {
                _logger.LogInformation("Checking for Categories table...");

                var sql = @"
                    SELECT table_name
                    FROM information_schema.tables
                    WHERE table_schema = 'public';";

                var tables = _context.Database.ExecuteSqlRaw(sql);
                _logger.LogInformation("Found {Count} tables in the database", tables);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing tables");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking Categories table");
            return new List<Category>();
        }


        var existingCategories = await _context.Categories
            .Take(count)
            .ToListAsync(cancellationToken);

        if (existingCategories.Count >= count)
        {
            _logger.LogInformation("Found {Count} existing categories. Skipping category seeding.", existingCategories.Count);
            return existingCategories;
        }


        var categoriesToCreate = count - existingCategories.Count;
        _logger.LogInformation("Creating {Count} additional companies...", categoriesToCreate);


        var newCategories = new List<Category>();

        newCategories.Add(new Category(
            "Ноутбуки та комп\'ютери",
            new Domain.ValueObjects.Slug("category-0"),
            "Категорія \"Ноутбуки та комп'ютери\" пропонує широкий вибір сучасних пристроїв для роботи, навчання та розваг." +
            " Від потужних ноутбуків для геймінгу та професійних завдань до компактних ультрабуків і настільних ПК. " +
            "Усі товари поєднують високу продуктивність, надійність та інноваційні технології. Знайдіть ідеальний пристрій для ваших потреб за доступною ціною!",
            new Domain.ValueObjects.Meta("Ноутбуки та комп\'ютери", "Категорія \"Ноутбуки та комп'ютери\" пропонує широкий вибір сучасних пристроїв для роботи, навчання та розваг.")
            ));
        newCategories.Add(new Category(
            "Смартфони, ТВ і електроніка",
            new Domain.ValueObjects.Slug("category-1"),
            "Категорія \"Смартфони, ТВ і електроніка\" пропонує сучасні гаджети для спілкування, розваг і роботи. Від потужних смартфонів із передовими камерами до смарт-телевізорів із високою роздільною здатністю та інноваційної електроніки. Обирайте якісні пристрої від провідних брендів для комфорту та продуктивності!",
            new Domain.ValueObjects.Meta("Смартфони, ТВ і електроніка", "Категорія \"Смартфони, ТВ і електроніка\" пропонує сучасні гаджети для спілкування, розваг і роботи.")
            ));
        newCategories.Add(new Category(
            "Побутова техніка",
            new Domain.ValueObjects.Slug("category-2"),
            "\r\nКатегорія \"Побутова техніка\" включає широкий асортимент пристроїв для дому: від холодильників і пральних машин до мікрохвильовок і пилососів. Сучасні технології забезпечують зручність, енергоефективність і довговічність. Обирайте надійну техніку від топових брендів для комфорту в кожній оселі!",
            new Domain.ValueObjects.Meta("Побутова техніка", "Категорія \"Побутова техніка\" включає широкий асортимент пристроїв для дому: від холодильників і пральних машин до мікрохвильовок і пилососів.")
            ));
        newCategories.Add(new Category(
            "Товари для дому",
            new Domain.ValueObjects.Slug("category-3"),
            "Категорія \"Товари для дому\" пропонує все для затишку та комфорту: посуд, текстиль, декор, меблі та аксесуари. Від практичних рішень для кухні до стильних елементів інтер’єру. Висока якість і сучасний дизайн допоможуть створити ідеальну атмосферу у вашій оселі за доступною ціною!",
            new Domain.ValueObjects.Meta("Товари для дому", "Категорія \"Товари для дому\" пропонує все для затишку та комфорту: посуд, текстиль, декор, меблі та аксесуари.")
            ));
        newCategories.Add(new Category(
            "Дача, сад і город",
            new Domain.ValueObjects.Slug("category-4"),
            "",
            new Domain.ValueObjects.Meta("", "")
            ));
        newCategories.Add(new Category(
            "Спорт і хобі",
            new Domain.ValueObjects.Slug("category-5"),
            "",
            new Domain.ValueObjects.Meta("", "")
            ));
        newCategories.Add(new Category(
            "Краса та здоров\'я",
            new Domain.ValueObjects.Slug("category-6"),
            "",
            new Domain.ValueObjects.Meta("", "")
            ));
        newCategories.Add(new Category(
            "Одяг, взуття та прикраси",
            new Domain.ValueObjects.Slug("category-7"),
            "",
            new Domain.ValueObjects.Meta("", "")
            ));
        Category subcategory1 = new Category(
            "Ноутбуки",
            new Domain.ValueObjects.Slug("category-0-0"),
            "",
            new Domain.ValueObjects.Meta("", "")
            );
        Category subcategory2 = new Category(
            "Планшети",
            new Domain.ValueObjects.Slug("category-0-1"),
            "",
            new Domain.ValueObjects.Meta("", "")
            );
        Category subcategory3 = new Category(
            "Комп\'ютери",
            new Domain.ValueObjects.Slug("category-0-2"),
            "",
            new Domain.ValueObjects.Meta("", "")
            );
        subcategory1.Update(parentId: newCategories[0].Id);
        subcategory2.Update(parentId: newCategories[0].Id);
        subcategory3.Update(parentId: newCategories[0].Id);
        newCategories.AddRange([subcategory1, subcategory2, subcategory3]);
        Category sc1sc1 = new Category(
            "ASUS",
            new Domain.ValueObjects.Slug("category-0-0-0"),
            "",
            new Domain.ValueObjects.Meta("", "")
            );
        Category sc2sc1 = new Category(
            "Samsung",
            new Domain.ValueObjects.Slug("category-0-0-0"),
            "",
            new Domain.ValueObjects.Meta("", "")
            );
        Category sc3sc1 = new Category(
            "Системні блоки (ПК)",
            new Domain.ValueObjects.Slug("category-0-0-0"),
            "",
            new Domain.ValueObjects.Meta("", "")
            );

        //newCategories.Add( new Category(
        //    "",
        //    new Domain.ValueObjects.Slug("category-"), 
        //    "", 
        //    new Domain.ValueObjects.Meta("", "" )
        //    ));


        await _context.Categories.AddRangeAsync(newCategories, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully created {Count} companies", newCategories.Count);

        // Return all companies (existing + newly created)
        return existingCategories.Concat(newCategories).ToList();

    }
}
