using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public class DeleteCompanyUserCommandHandler : IRequestHandler<DeleteCompanyUserCommand, bool>
{
    private readonly ICompanyUserRepository _repository;

    public DeleteCompanyUserCommandHandler(ICompanyUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteCompanyUserCommand request, CancellationToken cancellationToken)
    {
        //var item = await _repository.GetByIdAsync(request.Id);
        //if (item == null)
        //    return false;

        //await _repository.DeleteAsync(item.Id);
        //return true;
        return false;
    }
}


