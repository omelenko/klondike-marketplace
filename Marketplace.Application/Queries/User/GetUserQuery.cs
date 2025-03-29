using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.User;

public record GetUserQuery(Guid Id) : IRequest<UserResponse>;
