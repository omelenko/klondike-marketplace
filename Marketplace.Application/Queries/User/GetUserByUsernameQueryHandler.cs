using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.User;

public class GetUserByUsernameQueryHandler : IRequestHandler<GetUserByUsernameQuery, UserResponse>
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;

    public GetUserByUsernameQueryHandler(IUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<UserResponse> Handle(GetUserByUsernameQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByUsernameAsync(request.username, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<UserResponse>(item);
    }
}
