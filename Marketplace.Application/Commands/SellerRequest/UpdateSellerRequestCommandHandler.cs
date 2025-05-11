using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class UpdateSellerRequestCommandHandler : IRequestHandler<UpdateSellerRequestCommand, Unit>
{
    private readonly ISellerRequestRepository _repository;
    private readonly IMapper _mapper;

    public UpdateSellerRequestCommandHandler(ISellerRequestRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateSellerRequestCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Seller Request with ID {command.Id} not found.");

        item.Update(
            status: command.Status,
            additionalInfo: command.AdditionalInfo
        );


        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

