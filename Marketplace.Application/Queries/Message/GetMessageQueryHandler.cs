using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Message;

public class GetMessageQueryHandler : IRequestHandler<GetMessageQuery, MessageResponse>
{
    private readonly IMessageRepository _repository;
    private readonly IMapper _mapper;

    public GetMessageQueryHandler(IMessageRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<MessageResponse> Handle(GetMessageQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<MessageResponse>(item);
    }
}
