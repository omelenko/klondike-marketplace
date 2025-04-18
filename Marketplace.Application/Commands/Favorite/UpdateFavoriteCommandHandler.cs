using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Favorite;

public class UpdateFavoriteCommandHandler : IRequestHandler<UpdateFavoriteCommand, Unit>
{
    private readonly IFavoriteRepository _repository;
    private readonly IMapper _mapper;

    public UpdateFavoriteCommandHandler(IFavoriteRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateFavoriteCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Favorite with ID {command.Id} not found.");

        item.Update(
            region: command.Region,
            city: command.City,
            street: command.Street,
            postalCode: command.PostalCode
        );


        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

