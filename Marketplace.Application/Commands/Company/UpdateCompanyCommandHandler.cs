using AutoMapper;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class UpdateCompanyCommandHandler : IRequestHandler<UpdateCompanyCommand, Unit>
{
    private readonly ICompanyRepository _repository;
    private readonly IMapper _mapper;

    public UpdateCompanyCommandHandler(ICompanyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateCompanyCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Company with ID {command.Id} not found.");

        item.Update(
            name: command.Name,
            slug: command.Slug != null ? new Slug(command.Slug) : null,
            description: command.Description,
            image: command.ImageUrl != null ? new Url(command.ImageUrl) : null,
            contactEmail: command.ContactEmail != null ? new Email(command.ContactEmail) : null,
            contactPhone: command.ContactPhone != null ? new Phone(command.ContactPhone) : null,
            addressRegion: command.AddressRegion,
            addressStreet: command.AddressStreet,
            addressCity: command.AddressCity,
            addressPostalCode: command.AddressPostalCode
            );

        // Оновлюємо статус "обраної" компанії, якщо він вказаний
        if (command.IsFeatured.HasValue)
        {
            item.IsFeatured = command.IsFeatured.Value;
        }

        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

