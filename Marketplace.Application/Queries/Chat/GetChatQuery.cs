using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Chat;

public record GetChatQuery(Guid Id) : IRequest<ChatResponse>;
