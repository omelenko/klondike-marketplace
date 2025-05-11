using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public class StoreSellerRequestCommandHandler : IRequestHandler<StoreSellerRequestCommand, Guid>
{
    private readonly ISellerRequestRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IMapper _mapper;

    public StoreSellerRequestCommandHandler(ISellerRequestRepository repository, IMapper mapper, IUserRepository userRepository, ICompanyRepository companyRepository)
    {
        _repository = repository;
        _mapper = mapper;
        _userRepository = userRepository;
        _companyRepository = companyRepository;
    }

    public async Task<Guid> Handle(StoreSellerRequestCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
            throw new InvalidOperationException($"Користувача з ID {request.UserId} не знайдено.");

        var company = await _companyRepository.GetByIdAsync(request.CompanyId, cancellationToken);
        if (company == null)
            throw new InvalidOperationException($"Чат з ID {request.CompanyId} не знайдено.");

        var item = _mapper.Map<Domain.Entities.SellerRequest>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

