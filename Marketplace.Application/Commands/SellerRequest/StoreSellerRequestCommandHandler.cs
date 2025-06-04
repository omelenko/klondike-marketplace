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
        // TODO: Оновити після рефакторингу SellerRequest
        throw new NotImplementedException("StoreSellerRequestCommandHandler потребує оновлення після рефакторингу SellerRequest");
    }
}

