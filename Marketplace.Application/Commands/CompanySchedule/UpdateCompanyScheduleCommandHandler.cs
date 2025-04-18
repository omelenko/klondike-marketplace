using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanySchedule;

public class UpdateCompanyScheduleCommandHandler : IRequestHandler<UpdateCompanyScheduleCommand, Unit>
{
    private readonly ICompanyScheduleRepository _repository;
    private readonly IMapper _mapper;

    public UpdateCompanyScheduleCommandHandler(ICompanyScheduleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateCompanyScheduleCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"CompanySchedule with ID {command.Id} not found.");

        item.Update(
            openTime: command.OpenTime,
            closeTime: command.CloseTime,
            isClosed: command.IsClosed,
            day: command.Day
        );

        // Викликаємо метод Update із доменної моделі
        //item.Update(
        //    name: command.Name,
        //    slug: command.Slug != null ? new Slug(command.Slug) : null,
        //    description: command.Description,
        //    image: command.Image != null ? new Url(command.Image) : null,
        //    parentId: command.ParentId,
        //    metaTitle: command.MetaTitle,
        //    metaDescription: command.MetaDescription,
        //    metaImage: command.MetaImage != null ? new Url(command.MetaImage) : null
        //);

        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

