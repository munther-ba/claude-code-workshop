// src/ClientPortal.Api/Controllers/TransactionsController.cs
using ClientPortal.Api.Models;
using ClientPortal.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientPortal.Api.Controllers;

[ApiController]
[Route("api/accounts/{accountId}/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    public TransactionsController(ITransactionService transactionService) =>
        _transactionService = transactionService;

    [HttpGet]
    public async Task<IActionResult> GetByAccount(int accountId) =>
        Ok(await _transactionService.GetByAccountIdAsync(accountId));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var transaction = await _transactionService.GetByIdAsync(id);
        return transaction is null ? NotFound() : Ok(transaction);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int accountId, Transaction transaction)
    {
        transaction.AccountId = accountId;
        var created = await _transactionService.CreateAsync(transaction);
        return CreatedAtAction(nameof(GetById), new { accountId, id = created.Id }, created);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await _transactionService.DeleteAsync(id) ? NoContent() : NotFound();
}
