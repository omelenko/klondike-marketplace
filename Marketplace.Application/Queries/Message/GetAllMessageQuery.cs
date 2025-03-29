using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Message;

public record GetAllMessageQuery() : IRequest<List<MessageResponse>>;
