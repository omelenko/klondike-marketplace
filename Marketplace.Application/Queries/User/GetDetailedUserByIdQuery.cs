using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.User;

public record GetDetailedUserByIdQuery(Guid Id) : IRequest<DetailedUserResponse>;
