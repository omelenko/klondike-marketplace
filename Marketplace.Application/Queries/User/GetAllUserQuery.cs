using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.User;

public record GetAllUserQuery() : IRequest<List<UserResponse>>;
