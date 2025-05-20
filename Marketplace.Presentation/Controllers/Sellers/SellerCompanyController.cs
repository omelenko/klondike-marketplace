using Marketplace.Application.Commands.Company;
using Marketplace.Application.Queries.Company;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Sellers;

[ApiController]
[Route("api/sellers/me/company")]
[Authorize(Roles = "Seller,SellerOwner")]
public class SellerCompanyController : BasicApiController
{
    private readonly IMediator _mediator;

    public SellerCompanyController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetCompany(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        var query = new GetSellerCompanyQuery(userId);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<CompanyResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Компанію не знайдено або ви не є продавцем цієї компанії."));
    }

    [HttpPut]
    [Authorize(Roles = "SellerOwner")]
    public async Task<IActionResult> UpdateCompany([FromBody] UpdateSellerCompanyCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };
        var result = await _mediator.Send(commandWithUserId, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Компанію успішно оновлено."))
            : NotFound(ApiResponse.Failure("Компанію не знайдено або ви не є власником цієї компанії."));
    }

    [HttpPatch]
    [Authorize(Roles = "SellerOwner")]
    public async Task<IActionResult> PatchCompany([FromBody] Dictionary<string, object> patchData, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        var command = new PatchSellerCompanyCommand(userId, patchData);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Компанію успішно оновлено."))
            : NotFound(ApiResponse.Failure("Компанію не знайдено або ви не є власником цієї компанії."));
    }

    [HttpPost("deactivate")]
    [Authorize(Roles = "SellerOwner")]
    public async Task<IActionResult> DeactivateCompany(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        var command = new DeactivateSellerCompanyCommand(userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Компанію успішно деактивовано."))
            : NotFound(ApiResponse.Failure("Компанію не знайдено або ви не є власником цієї компанії."));
    }

    [HttpPost("activate")]
    [Authorize(Roles = "SellerOwner")]
    public async Task<IActionResult> ActivateCompany(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId()!.Value;

        var command = new ActivateSellerCompanyCommand(userId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Компанію успішно активовано."))
            : NotFound(ApiResponse.Failure("Компанію не знайдено або ви не є власником цієї компанії."));
    }

    [HttpPost("image")]
    [Authorize(Roles = "SellerOwner")]
    public async Task<IActionResult> UploadImage([FromForm] IFormFile image, CancellationToken cancellationToken)
    {
        if (image == null || image.Length == 0)
            return BadRequest("No file uploaded.");

        var userId = GetCurrentUserId()!.Value;

        var command = new UploadSellerCompanyImageCommand(userId, image);
        var imageUrl = await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(new { imageUrl }, "Зображення успішно завантажено."));
    }

    [HttpPost("meta-image")]
    [Authorize(Roles = "SellerOwner")]
    public async Task<IActionResult> UploadMetaImage([FromForm] IFormFile image, CancellationToken cancellationToken)
    {
        if (image == null || image.Length == 0)
            return BadRequest("No file uploaded.");

        var userId = GetCurrentUserId()!.Value;

        var command = new UploadSellerCompanyMetaImageCommand(userId, image);
        var imageUrl = await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse<object>.SuccessWithData(new { imageUrl }, "Мета-зображення успішно завантажено."));
    }
}
