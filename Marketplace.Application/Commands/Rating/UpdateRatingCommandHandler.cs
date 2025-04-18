using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Rating;

public class UpdateRatingCommandHandler : IRequestHandler<UpdateRatingCommand, Unit>
{
    private readonly IRatingRepository _repository;
    private readonly IMapper _mapper;

    public UpdateRatingCommandHandler(IRatingRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateRatingCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Rating with ID {command.Id} not found.");

        item.Update(
            service: command.Service,
            deliveryTime: command.DeliveryTime,
            accuracy: command.Accuracy,
            comment: command.Comment
        );


        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

