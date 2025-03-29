using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Message;

public class GetAllMessageQueryHandler : IRequestHandler<GetAllMessageQuery, List<MessageResponse>>
{
    private readonly IMessageRepository _repository;
    private readonly IMapper _mapper;

    public GetAllMessageQueryHandler(IMessageRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<MessageResponse>> Handle(GetAllMessageQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<MessageResponse>>(items);
    }
}
