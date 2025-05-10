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
        var item = await _repository.GetByEmailAsync(request.email, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<UserResponse>(item);
    }
}
