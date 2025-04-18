using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanySchedule;

public class StoreCompanyScheduleCommandHandler : IRequestHandler<StoreCompanyScheduleCommand, Guid>
{
    private readonly ICompanyScheduleRepository _repository;
    private readonly IMapper _mapper;

    public StoreCompanyScheduleCommandHandler(ICompanyScheduleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreCompanyScheduleCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.CompanySchedule>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

