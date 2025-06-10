using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.OrderNote;

public class GetOrderNotesQueryHandler : IRequestHandler<GetOrderNotesQuery, List<OrderNoteResponse>>
{
    private readonly IOrderNoteRepository _orderNoteRepository;
    private readonly IMapper _mapper;

    public GetOrderNotesQueryHandler(
        IOrderNoteRepository orderNoteRepository,
        IMapper mapper)
    {
        _orderNoteRepository = orderNoteRepository;
        _mapper = mapper;
    }

    public async Task<List<OrderNoteResponse>> Handle(GetOrderNotesQuery request, CancellationToken cancellationToken)
    {
        var orderNotes = await _orderNoteRepository.GetByOrderIdAsync(request.OrderId, cancellationToken);
        return _mapper.Map<List<OrderNoteResponse>>(orderNotes);
    }
}
