using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.User;

public class GetAllUserQueryHandler : IRequestHandler<GetAllUserQuery, List<UserResponse>>
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;

    public GetAllUserQueryHandler(IUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<UserResponse>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<UserResponse>>(items);
    }
}
