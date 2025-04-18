using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Chat;

public class GetChatQueryHandler : IRequestHandler<GetChatQuery, ChatResponse>
{
    private readonly IChatRepository _repository;
    private readonly IMapper _mapper;

    public GetChatQueryHandler(IChatRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ChatResponse> Handle(GetChatQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<ChatResponse>(item);
    }
}
