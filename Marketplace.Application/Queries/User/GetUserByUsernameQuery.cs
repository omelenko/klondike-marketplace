using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.User;

public record GetUserByUsernameQuery(string username) : IRequest<UserResponse>;
