using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public class WishlistItem : IEntity
{
    public Guid Id { get; private set; }
    public Guid WishlistId { get; private set; }
    public Wishlist Wishlist { get; private set; }
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; }
    private WishlistItem() { }
    public WishlistItem(
        Guid wishlistId, 
        Guid productId
        )
    {
        if (wishlistId == Guid.Empty)
            throw new ArgumentNullException(nameof(wishlistId));
        if (productId == Guid.Empty)
            throw new ArgumentNullException(nameof(productId));

        //validation?

        Id = Guid.NewGuid();
        WishlistId = wishlistId;
        ProductId = productId;
    }
}
