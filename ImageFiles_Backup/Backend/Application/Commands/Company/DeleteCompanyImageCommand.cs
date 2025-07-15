using MediatR;

namespace Marketplace.Application.Commands.Company;

/// <summary>
/// Команда для видалення основного зображення компанії
/// </summary>
public record DeleteCompanyImageCommand(
    Guid CompanyId
) : IRequest<bool>;
