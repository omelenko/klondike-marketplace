namespace Marketplace.Application.Responses;

public class CategoryStatsResponse
{
    public int TotalCategories { get; set; }
    public int RootCategories { get; set; }
    public int TotalProducts { get; set; }
    public int CategoriesWithProducts { get; set; }
    public int EmptyCategories { get; set; }
    public int MaxDepth { get; set; }
    public double AverageProductsPerCategory { get; set; }

    public CategoryStatsResponse() { }

    public CategoryStatsResponse(
        int totalCategories, 
        int rootCategories, 
        int totalProducts, 
        int categoriesWithProducts, 
        int emptyCategories, 
        int maxDepth, 
        double averageProductsPerCategory)
    {
        TotalCategories = totalCategories;
        RootCategories = rootCategories;
        TotalProducts = totalProducts;
        CategoriesWithProducts = categoriesWithProducts;
        EmptyCategories = emptyCategories;
        MaxDepth = maxDepth;
        AverageProductsPerCategory = averageProductsPerCategory;
    }
}
