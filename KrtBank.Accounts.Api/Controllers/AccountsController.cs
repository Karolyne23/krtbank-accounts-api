using KrtBank.Accounts.Application.DTOs;
using KrtBank.Accounts.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace KrtBank.Accounts.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromServices] CreateAccountUseCase useCase,
        [FromBody] CreateAccountRequest request)
    {
        var response = await useCase.ExecuteAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        [FromServices] GetAccountByIdUseCase useCase,
        Guid id)
    {
        var response = await useCase.ExecuteAsync(id);

        if (response is null)
            return NotFound();

        return Ok(response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        [FromServices] UpdateAccountUseCase useCase,
        Guid id,
        [FromBody] UpdateAccountRequest request)
    {
        var response = await useCase.ExecuteAsync(id, request);

        if (response is null)
            return NotFound();

        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        [FromServices] DeleteAccountUseCase useCase,
        Guid id)
    {
        await useCase.ExecuteAsync(id);
        return NoContent();
    }
}
