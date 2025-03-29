using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Message;

public record GetMessageQuery(Guid Id) : IRequest<MessageResponse>;
