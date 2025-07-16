using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Category;

public class GetCategoryTreeQueryHandler : IRequestHandler<GetCategoryTreeQuery, IEnumerable<CategoryTreeResponse>>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetCategoryTreeQueryHandler(
        ICategoryRepository categoryRepository,
        IProductRepository productRepository,
        IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CategoryTreeResponse>> Handle(GetCategoryTreeQuery request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"🌳 Building category tree with filter: '{request.Filter}'");

        // Отримуємо всі категорії
        Expression<Func<Domain.Entities.Category, bool>>? filter = null;
        if (!string.IsNullOrEmpty(request.Filter))
        {
            var filterLower = request.Filter.ToLower();
            filter = c => c.Name.ToLower().Contains(filterLower) || c.Slug.Value.ToLower().Contains(filterLower);
        }

        var allCategories = await _categoryRepository.GetAllAsync(filter, cancellationToken: cancellationToken);
        
        // Створюємо словник для швидкого пошуку
        var categoryDict = new Dictionary<Guid, CategoryTreeResponse>();
        
        // Спочатку створюємо всі вузли
        foreach (var category in allCategories)
        {
            var productCount = await _productRepository.CountByCategoryAsync(category.Id, cancellationToken);
            
            var treeNode = new CategoryTreeResponse(
                category.Id,
                category.Name,
                category.Slug.Value,
                category.Description,
                category.Image?.Value ?? string.Empty,
                category.ParentId == Guid.Empty ? null : category.ParentId,
                productCount,
                0 // Level буде розраховано пізніше
            );
            
            categoryDict[category.Id] = treeNode;
        }

        // Будуємо ієрархію та розраховуємо рівні
        var rootCategories = new List<CategoryTreeResponse>();
        
        foreach (var node in categoryDict.Values)
        {
            if (node.ParentId == null)
            {
                // Це корінна категорія
                node.Level = 0;
                rootCategories.Add(node);
                BuildHierarchy(node, categoryDict, 0);
            }
            else if (categoryDict.ContainsKey(node.ParentId.Value))
            {
                // Додаємо до батьківської категорії
                var parent = categoryDict[node.ParentId.Value];
                parent.Children.Add(node);
            }
        }

        // Сортуємо результат
        SortCategories(rootCategories);

        Console.WriteLine($"🌳 Built category tree with {rootCategories.Count} root categories");

        return rootCategories;
    }

    private void BuildHierarchy(CategoryTreeResponse parent, Dictionary<Guid, CategoryTreeResponse> categoryDict, int level)
    {
        parent.Level = level;
        
        foreach (var child in parent.Children)
        {
            BuildHierarchy(child, categoryDict, level + 1);
        }
    }

    private void SortCategories(List<CategoryTreeResponse> categories)
    {
        categories.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
        
        foreach (var category in categories)
        {
            if (category.Children.Any())
            {
                SortCategories(category.Children);
            }
        }
    }
}
