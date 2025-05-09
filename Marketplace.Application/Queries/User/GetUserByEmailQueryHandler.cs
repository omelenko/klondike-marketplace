using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.User;

public class GetUserByEmailQueryHandler : IRequestHandler<GetUserByEmailQuery, UserResponse>
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;

    public GetUserByEmailQueryHandler(IUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<UserResponse> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByEmailOrUsernameAsync(request.Email, cancellationToken);
        if (user == null)
            return null;

        return _mapper.Map<UserResponse>(user);
    }
}
