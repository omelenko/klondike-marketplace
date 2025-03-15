using Marketplace.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public class ProductImage : IEntity
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; }
    public Url Image { get; private set; }
    private ProductImage() { }
    public ProductImage(
        Guid productId, 
        Url image
        )
    {
        if (productId == Guid.Empty)
            throw new ArgumentNullException(nameof(productId));
        //TODO: доробити + валідація

        Id = Guid.NewGuid();
        ProductId = productId;
        Image = image;
    }
}
