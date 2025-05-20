using MediatR;

namespace Marketplace.Application.Commands.CompanySchedule;

public record DeleteCompanyScheduleCommand(Guid Id) : IRequest<bool>
{
    public Guid? CompanyId { get; init; }

    public DeleteCompanyScheduleCommand(Guid id, Guid companyId) : this(id)
    {
        CompanyId = companyId;
    }
};
