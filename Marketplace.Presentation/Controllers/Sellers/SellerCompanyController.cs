using Marketplace.Application.Commands.Company;
using Marketplace.Application.Commands.Meta;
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
    [HttpPost("{id}/meta-image")]
    public async Task<IActionResult> UploadMetaImage([FromRoute] Guid id, IFormFile image, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи команія існує
        var companyQuery = new GetCompanyQuery(id);
        var company = await _mediator.Send(companyQuery, cancellationToken);

        if (company == null)
        {
            return NotFound();
        }

        // Зчитуємо файл у масив байтів
        using var memoryStream = new MemoryStream();
        await image.CopyToAsync(memoryStream, cancellationToken);
        var imageBytes = memoryStream.ToArray();

        // Створюємо команду для завантаження зображення
        var command = new UploadMetaImageCommand("company", id, image);
        //var command = new UploadCompanyMetaImageCommand(id, imageBytes, image.FileName, image.ContentType);
        var result = await _mediator.Send(command, cancellationToken);

        return result != null ? Ok(new { success = true }) : BadRequest();
    }

    //[HttpDelete("{id}/meta-image")]
    //public async Task<IActionResult> DeleteMetaImage([FromRoute] Guid id, CancellationToken cancellationToken)
    //{
    //    // Перевіряємо, чи команія існує
    //    var companyQuery = new GetCompanyQuery(id);
    //    var company = await _mediator.Send(companyQuery, cancellationToken);

    //    if (company == null)
    //    {
    //        return NotFound();
    //    }

    //    // Видаляємо мета-зображення
    //    var command = new DeleteMetaImageCommand("company", id);
    //    var result = await _mediator.Send(command, cancellationToken);

    //    return result ? NoContent() : NotFound();
    //}
}
