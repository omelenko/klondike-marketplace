using AutoMapper;
using Marketplace.Application.Services.UserRole;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public class StoreCompanyUserCommandHandler : IRequestHandler<StoreCompanyUserCommand, Guid>
{
    private readonly ICompanyUserRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUserRoleService _userRoleService;

    public StoreCompanyUserCommandHandler(
        ICompanyUserRepository repository,
        IMapper mapper,
        IUserRoleService userRoleService)
    {
        _repository = repository;
        _mapper = mapper;
        _userRoleService = userRoleService;
    }

    public async Task<Guid> Handle(StoreCompanyUserCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.CompanyUser>(request);
        await _repository.AddAsync(item, cancellationToken);

        // Якщо користувач є власником компанії, оновлюємо його роль
        if (request.IsOwner)
        {
            await _userRoleService.UpdateUserRoleBasedOnCompanyOwnershipAsync(
                item.UserId,
                true,
                cancellationToken);
        }

        return item.UserId;
    }
}

