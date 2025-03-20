using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Review;

public class UpdateReviewCommandHandler : IRequestHandler<UpdateReviewCommand, Unit>
{
    private readonly IReviewRepository _repository;
    private readonly IMapper _mapper;

    public UpdateReviewCommandHandler(IReviewRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateReviewCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id);
        if (item == null)
            throw new InvalidOperationException($"Review with ID {command.Id} not found.");

        // Викликаємо метод Update із доменної моделі
        //item.Update(
        //    name: command.Name,
        //    slug: command.Slug != null ? new Slug(command.Slug) : null,
        //    description: command.Description,
        //    image: command.Image != null ? new Url(command.Image) : null,
        //    parentId: command.ParentId,
        //    metaTitle: command.MetaTitle,
        //    metaDescription: command.MetaDescription,
        //    metaImage: command.MetaImage != null ? new Url(command.MetaImage) : null
        //);

        await _repository.UpdateAsync(item);
        return Unit.Value;
    }
}

