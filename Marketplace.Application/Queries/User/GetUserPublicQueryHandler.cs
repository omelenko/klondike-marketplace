﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.User;

public class GetUserPublicQueryHandler : IRequestHandler<GetUserPublicQuery, UserPublicDto>
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;

    public GetUserPublicQueryHandler(IUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<UserPublicDto> Handle(GetUserPublicQuery request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (user == null)
            return null;

        return _mapper.Map<UserPublicDto>(user);
    }
}
