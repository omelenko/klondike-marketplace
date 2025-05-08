using Marketplace.Domain.ValueObjects;

namespace Marketplace.Domain.Entities;

public class ProductImage : IEntity
{
    private Url _image;
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public int Order { get; set; }
    public Url Image
    {
        get => _image;
        set => UpdateImage(value);
    }

    private ProductImage() { }

    public ProductImage(Guid productId, Url image)
    {
        ValidateCreation(productId, image);

        Id = Guid.NewGuid();
        ProductId = productId;
        Image = image;
    }

    public void Update(Url? image = null, int? order = null)
    {
        if (image != null) UpdateImage(image);
        if (order != null) UpdateOrder(order.Value);
    }


    private void UpdateOrder(int order)
    {
        Order = order;
    }
    private void UpdateImage(Url image)
    {
        _image = image ?? throw new ArgumentNullException(nameof(image));
    }

    private void ValidateCreation(Guid productId, Url image)
    {
        if (productId == Guid.Empty) throw new ArgumentNullException(nameof(productId));
        if (image == null) throw new ArgumentNullException(nameof(image));
    }
}
