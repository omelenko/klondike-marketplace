using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Order;

public class AddOrderNoteCommandHandler : IRequestHandler<AddOrderNoteCommand, OrderNoteResponse?>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderNoteRepository _orderNoteRepository;
    private readonly IUserRepository _userRepository;

    public AddOrderNoteCommandHandler(
        IOrderRepository orderRepository,
        IOrderNoteRepository orderNoteRepository,
        IUserRepository userRepository)
    {
        _orderRepository = orderRepository;
        _orderNoteRepository = orderNoteRepository;
        _userRepository = userRepository;
    }

    public async Task<OrderNoteResponse?> Handle(AddOrderNoteCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order == null)
            return null;

        var createdBy = "Admin";
        if (request.CreatedByUserId.HasValue)
        {
            var user = await _userRepository.GetByIdAsync(request.CreatedByUserId.Value, cancellationToken);
            if (user != null)
            {
                createdBy = user.Username ?? user.Email.Value ?? "Admin";
            }
        }

        var orderNote = new OrderNote(
            request.OrderId,
            request.Note,
            createdBy
        );

        await _orderNoteRepository.AddAsync(orderNote, cancellationToken);

        return new OrderNoteResponse
        {
            Id = orderNote.Id,
            OrderId = orderNote.OrderId,
            Content = orderNote.Content,
            CreatedBy = orderNote.CreatedBy,
            CreatedAt = orderNote.CreatedAt
        };
    }
}
