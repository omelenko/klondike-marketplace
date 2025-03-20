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
        ValidateCreation(wishlistId, productId);

        Id = Guid.NewGuid();
        WishlistId = wishlistId;
        ProductId = productId;
    }

    //public void Update(
    //    Guid? wishlistId = null,
    //    Guid? productId = null)
    //{
    //    if (wishlistId != null) UpdateWishlistId((Guid)wishlistId);
    //    if (productId != null) UpdateProductId((Guid)productId);
    //}

    //public void UpdateWishlistId(Guid wishlistId)
    //{
    //    if (wishlistId == Guid.Empty)
    //        throw new ArgumentNullException(nameof(wishlistId));
    //    WishlistId = wishlistId;
    //}

    //public void UpdateProductId(Guid productId)
    //{
    //    if (productId == Guid.Empty)
    //        throw new ArgumentNullException(nameof(productId));
    //    ProductId = productId;
    //}

    private void ValidateCreation(Guid wishlistId, Guid productId)
    {
        if (wishlistId == Guid.Empty)
            throw new ArgumentNullException(nameof(wishlistId));
        if (productId == Guid.Empty)
            throw new ArgumentNullException(nameof(productId));
    }
}
