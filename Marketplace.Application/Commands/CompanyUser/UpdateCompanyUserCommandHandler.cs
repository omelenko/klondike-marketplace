using AutoMapper;
using Marketplace.Application.Services.UserRole;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public class UpdateCompanyUserCommandHandler : IRequestHandler<UpdateCompanyUserCommand, Unit>
{
    private readonly ICompanyUserRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUserRoleService _userRoleService;

    public UpdateCompanyUserCommandHandler(
        ICompanyUserRepository repository,
        IMapper mapper,
        IUserRoleService userRoleService)
    {
        _repository = repository;
        _mapper = mapper;
        _userRoleService = userRoleService;
    }

    public async Task<Unit> Handle(UpdateCompanyUserCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"CompanyUser with ID {command.Id} not found.");

        // Зберігаємо попереднє значення IsOwner для порівняння
        bool wasOwner = item.IsOwner;

        // Оновлюємо статус власника
        item.Update(
            isOwner: command.IsOwner
        );

        await _repository.UpdateAsync(item, cancellationToken);

        // Якщо статус власника змінився, оновлюємо роль користувача
        if (command.IsOwner.HasValue && wasOwner != command.IsOwner.Value)
        {
            await _userRoleService.UpdateUserRoleBasedOnCompanyOwnershipAsync(
                item.UserId,
                command.IsOwner.Value,
                cancellationToken);
        }

        return Unit.Value;
    }
}

