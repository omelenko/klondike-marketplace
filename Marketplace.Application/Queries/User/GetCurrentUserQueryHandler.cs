﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.User;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, UserDto>
{
    private readonly IUserRepository _repository;
    private readonly IAddressRepository _addressRepository;
    private readonly IMapper _mapper;

    public GetCurrentUserQueryHandler(IUserRepository repository, IAddressRepository addressRepository, IMapper mapper)
    {
        _repository = repository;
        _addressRepository = addressRepository;
        _mapper = mapper;
    }

    public async Task<UserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
            return null;

        var userDto = _mapper.Map<UserDto>(user);

        // Завантажуємо адреси користувача
        var addresses = await _addressRepository.GetAllAsync(
            filter: a => a.UserId == request.UserId,
            orderBy: "CreatedAt",
            descending: true,
            cancellationToken: cancellationToken);

        userDto.Addresses = _mapper.Map<List<AddressResponse>>(addresses);

        return userDto;
    }
}
