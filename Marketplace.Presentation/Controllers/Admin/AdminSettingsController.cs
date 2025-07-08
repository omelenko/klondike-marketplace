using Marketplace.Application.Commands.Setting;
using Marketplace.Application.Queries.Setting;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Admin;

[ApiController]
[Route("api/admin/settings")]
[Authorize(Roles = "Admin")] // Тільки адміністратори
public class AdminSettingsController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminSettingsController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpGet("general")]
    public async Task<IActionResult> GetGeneralSettings(CancellationToken cancellationToken)
    {
        var query = new GetSettingsByCategoryQuery("general");
        var settings = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
    }

    [HttpPut("general")]
    public async Task<IActionResult> UpdateGeneralSettings([FromBody] Dictionary<string, string> settings, CancellationToken cancellationToken)
    {
        var command = new UpdateSettingsCommand("general", settings);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("General settings updated successfully"))
            : BadRequest(ApiResponse.Failure("Failed to update general settings"));
    }

    [HttpGet("payment")]
    public async Task<IActionResult> GetPaymentSettings(CancellationToken cancellationToken)
    {
        var query = new GetSettingsByCategoryQuery("payment");
        var settings = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
    }

    [HttpPut("payment")]
    public async Task<IActionResult> UpdatePaymentSettings([FromBody] Dictionary<string, string> settings, CancellationToken cancellationToken)
    {
        var command = new UpdateSettingsCommand("payment", settings);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Payment settings updated successfully"))
            : BadRequest(ApiResponse.Failure("Failed to update payment settings"));
    }

    [HttpGet("shipping")]
    public async Task<IActionResult> GetShippingSettings(CancellationToken cancellationToken)
    {
        var query = new GetSettingsByCategoryQuery("shipping");
        var settings = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
    }

    [HttpPut("shipping")]
    public async Task<IActionResult> UpdateShippingSettings([FromBody] Dictionary<string, string> settings, CancellationToken cancellationToken)
    {
        var command = new UpdateSettingsCommand("shipping", settings);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Shipping settings updated successfully"))
            : BadRequest(ApiResponse.Failure("Failed to update shipping settings"));
    }

    [HttpGet("email")]
    public async Task<IActionResult> GetEmailSettings(CancellationToken cancellationToken)
    {
        var query = new GetSettingsByCategoryQuery("email");
        var settings = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
    }

    [HttpPut("email")]
    public async Task<IActionResult> UpdateEmailSettings([FromBody] Dictionary<string, string> settings, CancellationToken cancellationToken)
    {
        var command = new UpdateSettingsCommand("email", settings);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Email settings updated successfully"))
            : BadRequest(ApiResponse.Failure("Failed to update email settings"));
    }

    [HttpGet("api")]
    public async Task<IActionResult> GetApiSettings(CancellationToken cancellationToken)
    {
        var query = new GetSettingsByCategoryQuery("api");
        var settings = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<Dictionary<string, string>>.SuccessWithData(settings));
    }

    [HttpPut("api")]
    public async Task<IActionResult> UpdateApiSettings([FromBody] Dictionary<string, string> settings, CancellationToken cancellationToken)
    {
        var command = new UpdateSettingsCommand("api", settings);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("API settings updated successfully"))
            : BadRequest(ApiResponse.Failure("Failed to update API settings"));
    }


}
