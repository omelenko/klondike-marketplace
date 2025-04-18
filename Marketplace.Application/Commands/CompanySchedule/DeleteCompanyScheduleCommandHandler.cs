using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanySchedule;

public class DeleteCompanyScheduleCommandHandler : IRequestHandler<DeleteCompanyScheduleCommand, bool>
{
    private readonly ICompanyScheduleRepository _repository;

    public DeleteCompanyScheduleCommandHandler(ICompanyScheduleRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteCompanyScheduleCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


