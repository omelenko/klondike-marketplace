using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.OrderNote;

public record GetOrderNotesQuery(Guid OrderId) : IRequest<List<OrderNoteResponse>>;
