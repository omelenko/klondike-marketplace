using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.User;

public record GetUserByEmailQuery(string email) : IRequest<UserResponse>;
