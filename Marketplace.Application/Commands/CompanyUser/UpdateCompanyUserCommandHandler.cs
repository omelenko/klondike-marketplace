using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public class UpdateCompanyUserCommandHandler : IRequestHandler<UpdateCompanyUserCommand, Unit>
{
    private readonly ICompanyUserRepository _repository;
    private readonly IMapper _mapper;

    public UpdateCompanyUserCommandHandler(ICompanyUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateCompanyUserCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"CompanyUser with ID {command.Id} not found.");


        item.Update(
            isOwner: command.IsOwner
        );

        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

