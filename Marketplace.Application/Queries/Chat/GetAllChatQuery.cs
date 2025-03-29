using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Chat;

public record GetAllChatQuery() : IRequest<List<ChatResponse>>;
