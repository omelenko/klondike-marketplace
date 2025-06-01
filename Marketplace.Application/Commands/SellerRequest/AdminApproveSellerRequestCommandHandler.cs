using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class AdminApproveSellerRequestCommandHandler : IRequestHandler<AdminApproveSellerRequestCommand, bool>
{
    private readonly ISellerRequestRepository _repository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IUserRepository _userRepository;

    public AdminApproveSellerRequestCommandHandler(
        ISellerRequestRepository repository,
        ICompanyUserRepository companyUserRepository,
        IUserRepository userRepository)
    {
        _repository = repository;
        _companyUserRepository = companyUserRepository;
        _userRepository = userRepository;
    }

    public async Task<bool> Handle(AdminApproveSellerRequestCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо запит на роль продавця
        var sellerRequest = await _repository.GetByIdAsync(request.RequestId, cancellationToken);
        if (sellerRequest == null)
        {
            throw new InvalidOperationException($"Запит з ID {request.RequestId} не знайдено.");
        }

        var user = await _userRepository.GetByIdAsync(sellerRequest.UserId, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException($"Користувача з ID {sellerRequest.UserId} не знайдено.");
        }

        user.UpdateRole(Domain.Entities.Role.Seller);

        // Додаємо користувача до компанії як продавця
        var companyUser = new Domain.Entities.CompanyUser(
            sellerRequest.CompanyId,
            sellerRequest.UserId,
            false // Не власник
        );
        // Схвалюємо запит
        await _repository.ApproveAsync(request.RequestId, request.AdminId, cancellationToken);

        await _companyUserRepository.AddAsync(companyUser, cancellationToken);

        return true;
    }
}
