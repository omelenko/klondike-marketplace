using MediatR;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Application.Queries.User;

public class GetDetailedUserByIdQueryHandler : IRequestHandler<GetDetailedUserByIdQuery, DetailedUserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IReviewRepository _reviewRepository;
    private readonly IRatingRepository _ratingRepository;
    private readonly ISellerRequestRepository _sellerRequestRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IWishlistRepository _wishlistRepository;
    private readonly IChatRepository _chatRepository;
    private readonly INotificationRepository _notificationRepository;

    public GetDetailedUserByIdQueryHandler(
        IUserRepository userRepository,
        IOrderRepository orderRepository,
        ICompanyUserRepository companyUserRepository,
        IReviewRepository reviewRepository,
        IRatingRepository ratingRepository,
        ISellerRequestRepository sellerRequestRepository,
        ICartRepository cartRepository,
        IWishlistRepository wishlistRepository,
        IChatRepository chatRepository,
        INotificationRepository notificationRepository)
    {
        _userRepository = userRepository;
        _orderRepository = orderRepository;
        _companyUserRepository = companyUserRepository;
        _reviewRepository = reviewRepository;
        _ratingRepository = ratingRepository;
        _sellerRequestRepository = sellerRequestRepository;
        _cartRepository = cartRepository;
        _wishlistRepository = wishlistRepository;
        _chatRepository = chatRepository;
        _notificationRepository = notificationRepository;
    }

    public async Task<DetailedUserResponse> Handle(GetDetailedUserByIdQuery request, CancellationToken cancellationToken)
    {
        // Get user with approved by user
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken, u => u.ApprovedByUser);
        if (user == null)
            return null;

        var response = new DetailedUserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email.Value,
            Birthday = user.Birthday,
            Role = user.Role,
            RoleString = user.Role.ToString(),
            LastSeenAt = user.LastSeenAt,
            EmailConfirmed = user.EmailConfirmed,
            EmailConfirmedAt = user.EmailConfirmedAt,
            IsApproved = user.IsApproved,
            ApprovedAt = user.ApprovedAt,
            ApprovedByUserId = user.ApprovedByUserId,
            ApprovedByUsername = user.ApprovedByUser?.Username,
            CreatedAt = DateTime.UtcNow // TODO: Add CreatedAt to User entity
        };

        // Load related data in parallel
        var tasks = new List<Task>
        {
            LoadOrdersAsync(request.Id, response, cancellationToken),
            LoadCompaniesAsync(request.Id, response, cancellationToken),
            LoadReviewsAsync(request.Id, response, cancellationToken),
            LoadRatingsAsync(request.Id, response, cancellationToken),
            LoadSellerRequestAsync(request.Id, response, cancellationToken),
            LoadCartAsync(request.Id, response, cancellationToken),
            LoadWishlistAsync(request.Id, response, cancellationToken),
            LoadChatsAsync(request.Id, response, cancellationToken),
            LoadNotificationsAsync(request.Id, response, cancellationToken)
        };

        await Task.WhenAll(tasks);

        // Calculate statistics
        CalculateStatistics(response);

        return response;
    }

    private async Task LoadOrdersAsync(Guid userId, DetailedUserResponse response, CancellationToken cancellationToken)
    {
        try
        {
            var orders = await _orderRepository.GetPagedAsync(
                filter: o => o.CustomerId == userId,
                orderBy: "CreatedAt",
                descending: true,
                page: 1,
                pageSize: 10,
                cancellationToken: cancellationToken);

            response.Orders = orders.Items.Select(o => new UserOrderSummary
            {
                Id = o.Id,
                TotalAmount = o.TotalPrice.Amount,
                Currency = o.TotalPrice.Currency.ToString(),
                Status = o.Status.ToString(),
                CreatedAt = o.CreatedAt,
                ItemsCount = 0 // TODO: Load order items count
            }).ToList();
        }
        catch (Exception)
        {
            response.Orders = new List<UserOrderSummary>();
        }
    }

    private async Task LoadCompaniesAsync(Guid userId, DetailedUserResponse response, CancellationToken cancellationToken)
    {
        try
        {
            var companyUsers = await _companyUserRepository.GetPagedAsync(
                filter: cu => cu.UserId == userId,
                orderBy: null,
                descending: false,
                page: 1,
                pageSize: 50,
                cancellationToken: cancellationToken,
                includes: cu => cu.Company);

            response.Companies = companyUsers.Items.Select(cu => new UserCompanySummary
            {
                Id = cu.Company.Id,
                Name = cu.Company.Name,
                Description = cu.Company.Description,
                IsOwner = cu.IsOwner,
                IsApproved = cu.Company.ApprovedAt.HasValue,
                CreatedAt = DateTime.UtcNow // TODO: Add CreatedAt to Company entity
            }).ToList();
        }
        catch (Exception)
        {
            response.Companies = new List<UserCompanySummary>();
        }
    }

    private async Task LoadReviewsAsync(Guid userId, DetailedUserResponse response, CancellationToken cancellationToken)
    {
        try
        {
            var reviews = await _reviewRepository.GetPagedAsync(
                filter: r => r.UserId == userId,
                orderBy: "CreatedAt",
                descending: true,
                page: 1,
                pageSize: 10,
                cancellationToken: cancellationToken,
                includes: r => r.Product);

            response.Reviews = reviews.Items.Select(r => new UserReviewSummary
            {
                Id = r.Id,
                ProductId = r.ProductId,
                ProductName = r.Product?.Name ?? "Unknown Product",
                Rating = (int)Math.Round((r.Rating.Service + r.Rating.DeliveryTime + r.Rating.Accuracy) / 3.0),
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            }).ToList();
        }
        catch (Exception)
        {
            response.Reviews = new List<UserReviewSummary>();
        }
    }

    private async Task LoadRatingsAsync(Guid userId, DetailedUserResponse response, CancellationToken cancellationToken)
    {
        try
        {
            var ratings = await _ratingRepository.GetPagedAsync(
                filter: r => r.UserId == userId,
                orderBy: "CreatedAt",
                descending: true,
                page: 1,
                pageSize: 10,
                cancellationToken: cancellationToken,
                includes: r => r.Product);

            response.Ratings = ratings.Items.Select(r => new UserRatingSummary
            {
                Id = r.Id,
                ProductId = r.ProductId,
                ProductName = r.Product?.Name ?? "Unknown Product",
                Value = (int)Math.Round((r.Service + r.DeliveryTime + r.Accuracy) / 3.0),
                CreatedAt = r.CreatedAt
            }).ToList();
        }
        catch (Exception)
        {
            response.Ratings = new List<UserRatingSummary>();
        }
    }

    private async Task LoadSellerRequestAsync(Guid userId, DetailedUserResponse response, CancellationToken cancellationToken)
    {
        try
        {
            var sellerRequests = await _sellerRequestRepository.GetPagedAsync(
                filter: sr => sr.UserId == userId,
                orderBy: "CreatedAt",
                descending: true,
                page: 1,
                pageSize: 1,
                cancellationToken: cancellationToken);

            var latestRequest = sellerRequests.Items.FirstOrDefault();
            if (latestRequest != null)
            {
                DateTime? processedAt = latestRequest.Status == Domain.Entities.RequestStatus.Approved
                    ? latestRequest.ApprovedAt
                    : latestRequest.RejectedAt;

                response.SellerRequest = new UserSellerRequestSummary
                {
                    Id = latestRequest.Id,
                    Status = latestRequest.Status.ToString(),
                    Reason = latestRequest.RejectionReason,
                    CreatedAt = latestRequest.CreatedAt,
                    ProcessedAt = processedAt,
                    ProcessedByUsername = null // TODO: Load processed by user info
                };
            }
        }
        catch (Exception)
        {
            response.SellerRequest = null;
        }
    }

    private async Task LoadCartAsync(Guid userId, DetailedUserResponse response, CancellationToken cancellationToken)
    {
        try
        {
            var carts = await _cartRepository.GetPagedAsync(
                filter: c => c.UserId == userId,
                orderBy: null,
                descending: false,
                page: 1,
                pageSize: 1,
                cancellationToken: cancellationToken);

            var cart = carts.Items.FirstOrDefault();
            if (cart != null)
            {
                response.Cart = new UserCartSummary
                {
                    Id = cart.Id,
                    ItemsCount = 0, // TODO: Load cart items count
                    TotalAmount = 0, // TODO: Calculate total amount
                    Currency = "UAH",
                    LastUpdated = DateTime.UtcNow // TODO: Add LastUpdated to Cart entity
                };
            }
        }
        catch (Exception)
        {
            response.Cart = null;
        }
    }

    private async Task LoadWishlistAsync(Guid userId, DetailedUserResponse response, CancellationToken cancellationToken)
    {
        try
        {
            var wishlists = await _wishlistRepository.GetPagedAsync(
                filter: w => w.UserId == userId,
                orderBy: null,
                descending: false,
                page: 1,
                pageSize: 1,
                cancellationToken: cancellationToken);

            var wishlist = wishlists.Items.FirstOrDefault();
            if (wishlist != null)
            {
                response.Wishlist = new UserWishlistSummary
                {
                    Id = wishlist.Id,
                    ItemsCount = 0, // TODO: Load wishlist items count
                    LastUpdated = DateTime.UtcNow // TODO: Add LastUpdated to Wishlist entity
                };
            }
        }
        catch (Exception)
        {
            response.Wishlist = null;
        }
    }

    private async Task LoadChatsAsync(Guid userId, DetailedUserResponse response, CancellationToken cancellationToken)
    {
        try
        {
            var chats = await _chatRepository.GetPagedAsync(
                filter: c => c.BuyerId == userId || c.SellerId == userId,
                orderBy: null,
                descending: false,
                page: 1,
                pageSize: 10,
                cancellationToken: cancellationToken,
                includes: c => c.Buyer);

            response.Chats = chats.Items.Select(c => new UserChatSummary
            {
                Id = c.Id,
                OtherUserId = c.BuyerId == userId ? c.SellerId : c.BuyerId,
                OtherUsername = c.BuyerId == userId ? c.Seller?.Username ?? "Unknown" : c.Buyer?.Username ?? "Unknown",
                UserRole = c.BuyerId == userId ? "Buyer" : "Seller",
                LastMessageAt = DateTime.UtcNow, // TODO: Get last message date
                UnreadMessagesCount = 0 // TODO: Count unread messages
            }).ToList();
        }
        catch (Exception)
        {
            response.Chats = new List<UserChatSummary>();
        }
    }

    private async Task LoadNotificationsAsync(Guid userId, DetailedUserResponse response, CancellationToken cancellationToken)
    {
        try
        {
            var notifications = await _notificationRepository.GetPagedAsync(
                filter: n => n.UserId == userId,
                orderBy: "CreatedAt",
                descending: true,
                page: 1,
                pageSize: 5,
                cancellationToken: cancellationToken);

            response.RecentNotifications = notifications.Items.Select(n => new UserNotificationSummary
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Text,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            }).ToList();
        }
        catch (Exception)
        {
            response.RecentNotifications = new List<UserNotificationSummary>();
        }
    }

    private void CalculateStatistics(DetailedUserResponse response)
    {
        response.Statistics = new UserStatistics
        {
            TotalOrders = response.Orders.Count,
            TotalSpent = response.Orders.Sum(o => o.TotalAmount),
            Currency = response.Orders.FirstOrDefault()?.Currency ?? "UAH",
            TotalReviews = response.Reviews.Count,
            AverageRatingGiven = response.Ratings.Any() ? response.Ratings.Average(r => r.Value) : 0,
            TotalCompanies = response.Companies.Count,
            ActiveChats = response.Chats.Count,
            UnreadNotifications = response.RecentNotifications.Count(n => !n.IsRead),
            LastOrderDate = response.Orders.FirstOrDefault()?.CreatedAt,
            LastLoginDate = response.LastSeenAt
        };
    }
}
