using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Chat;

public class GetAllChatQueryHandler : IRequestHandler<GetAllChatQuery, List<ChatResponse>>
{
    private readonly IChatRepository _repository;
    private readonly IMapper _mapper;

    public GetAllChatQueryHandler(IChatRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ChatResponse>> Handle(GetAllChatQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<ChatResponse>>(items);
    }
}
