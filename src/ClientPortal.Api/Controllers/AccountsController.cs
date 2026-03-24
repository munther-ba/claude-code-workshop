// src/ClientPortal.Api/Controllers/AccountsController.cs
using ClientPortal.Api.Models;
using ClientPortal.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientPortal.Api.Controllers;

[ApiController]
[Route("api/clients/{clientId}/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accountService;
    public AccountsController(IAccountService accountService) => _accountService = accountService;

    [HttpGet]
    public async Task<IActionResult> GetByClient(int clientId) =>
        Ok(await _accountService.GetByClientIdAsync(clientId));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var account = await _accountService.GetByIdAsync(id);
        return account is null ? NotFound() : Ok(account);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int clientId, Account account)
    {
        account.ClientId = clientId;
        var created = await _accountService.CreateAsync(account);
        return CreatedAtAction(nameof(GetById), new { clientId, id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Account account)
    {
        var updated = await _accountService.UpdateAsync(id, account);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await _accountService.DeleteAsync(id) ? NoContent() : NotFound();
}
