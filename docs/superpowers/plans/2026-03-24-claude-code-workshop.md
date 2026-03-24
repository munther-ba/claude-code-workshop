# Claude Code Workshop Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a progressive, 9-module teaching repository that demonstrates Claude Code's agentic capabilities using a .NET broker client portal as the example domain.

**Architecture:** Numbered markdown module guides + fully working .NET 8 Web API + Claude Code configuration files (agents, skills, hooks, rules, MCP). Each module builds on the previous, with git tags as checkpoints.

**Tech Stack:** .NET 8, Entity Framework Core, PostgreSQL 16, xUnit, Docker Compose, Claude Code CLI

**Spec:** `docs/superpowers/specs/2026-03-24-claude-code-workshop-design.md`

**Working directory:** All commands assume cwd is the repository root (`claude-code-workshop/`).

**Note on Tasks 11-12:** Module guides and README provide topic guidance, not full content. These are intended for agentic execution where Claude generates the documentation. If a human is executing, use the spec's module descriptions as source material.

---

## File Map

### Infrastructure
- Create: `docker-compose.yml` — PostgreSQL 16 container
- Create: `.gitignore` — .NET + node + Claude Code ignores
- Create: `README.md` — Overview, module list, troubleshooting

### Claude Code Configuration
- Create: `CLAUDE.md` — Project-level instructions
- Create: `.claude/rules/dotnet-conventions.md` — .NET naming/async rules
- Create: `.claude/rules/ef-core-patterns.md` — EF Core conventions
- Create: `.claude/rules/api-design.md` — REST API conventions
- Create: `.claude/agents/db-architect.md` — Database specialist agent
- Create: `.claude/agents/api-designer.md` — API design agent
- Create: `.claude/agents/code-reviewer.md` — Code review agent
- Create: `.claude/skills/add-entity/SKILL.md` — Entity scaffolding skill
- Create: `.claude/skills/add-migration/SKILL.md` — Migration skill
- Create: `.claude/skills/review/SKILL.md` — Code review skill
- Create: `.claude/settings.json` — Hooks configuration
- Create: `.mcp.json` — MCP server connections

### .NET Source Code
- Create: `src/ClientPortal.Api/ClientPortal.Api.csproj`
- Create: `src/ClientPortal.Api/Program.cs`
- Create: `src/ClientPortal.Api/appsettings.json`
- Create: `src/ClientPortal.Api/appsettings.Development.json`
- Create: `src/ClientPortal.Api/Models/Client.cs`
- Create: `src/ClientPortal.Api/Models/Account.cs`
- Create: `src/ClientPortal.Api/Models/Transaction.cs`
- Create: `src/ClientPortal.Api/Data/AppDbContext.cs`
- Create: `src/ClientPortal.Api/Services/IClientService.cs`
- Create: `src/ClientPortal.Api/Services/ClientService.cs`
- Create: `src/ClientPortal.Api/Services/IAccountService.cs`
- Create: `src/ClientPortal.Api/Services/AccountService.cs`
- Create: `src/ClientPortal.Api/Services/ITransactionService.cs`
- Create: `src/ClientPortal.Api/Services/TransactionService.cs`
- Create: `src/ClientPortal.Api/Controllers/ClientsController.cs`
- Create: `src/ClientPortal.Api/Controllers/AccountsController.cs`
- Create: `src/ClientPortal.Api/Controllers/TransactionsController.cs`

### Tests
- Create: `tests/ClientPortal.Tests/ClientPortal.Tests.csproj`
- Create: `tests/ClientPortal.Tests/Services/ClientServiceTests.cs`
- Create: `tests/ClientPortal.Tests/Services/AccountServiceTests.cs`
- Create: `tests/ClientPortal.Tests/Services/TransactionServiceTests.cs`

### Module Guides
- Create: `modules/00-prerequisites.md`
- Create: `modules/01a-your-first-session.md`
- Create: `modules/01b-rules-and-first-entity.md`
- Create: `modules/02-custom-agents.md`
- Create: `modules/03-skills-and-workflows.md`
- Create: `modules/04-hooks-and-automation.md`
- Create: `modules/05-mcp-integration.md`
- Create: `modules/06-parallel-agents.md`
- Create: `modules/07-full-workflow.md`

---

## Task 1: Project Scaffolding & Infrastructure

**Files:**
- Create: `docker-compose.yml`
- Create: `.gitignore`
- Create: `src/ClientPortal.Api/ClientPortal.Api.csproj`
- Create: `src/ClientPortal.Api/Program.cs`
- Create: `src/ClientPortal.Api/appsettings.json`
- Create: `src/ClientPortal.Api/appsettings.Development.json`
- Create: `tests/ClientPortal.Tests/ClientPortal.Tests.csproj`

- [ ] **Step 1: Create docker-compose.yml**

```yaml
services:
  postgres:
    image: postgres:16
    container_name: clientportal-db
    environment:
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
      POSTGRES_DB: clientportal
    ports:
      - "5432:5432"
    volumes:
      - pgdata:/var/lib/postgresql/data

volumes:
  pgdata:
```

- [ ] **Step 2: Create .gitignore**

Standard .NET + Node + Claude Code ignores:
```
bin/
obj/
*.user
*.suo
.vs/
node_modules/
.claude/worktrees/
appsettings.Production.json
```

- [ ] **Step 3: Create the .NET Web API project**

Run:
```bash
cd src && dotnet new webapi -n ClientPortal.Api --no-openapi && cd ..
```
Expected: Project created at `src/ClientPortal.Api/`

- [ ] **Step 4: Add EF Core packages**

Run:
```bash
cd src/ClientPortal.Api && dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL && dotnet add package Microsoft.EntityFrameworkCore.Design && cd ../..
```
Expected: Packages added to `.csproj`

- [ ] **Step 5: Create the test project**

Run:
```bash
cd tests && dotnet new xunit -n ClientPortal.Tests && cd ClientPortal.Tests && dotnet add reference ../../src/ClientPortal.Api/ClientPortal.Api.csproj && cd ../..
```
Expected: Test project with reference to API project

- [ ] **Step 6: Update Program.cs with EF Core and PostgreSQL**

Replace `src/ClientPortal.Api/Program.cs`:
```csharp
using ClientPortal.Api.Data;
using ClientPortal.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();

var app = builder.Build();

app.MapControllers();

app.Run();
```

- [ ] **Step 7: Configure connection string in appsettings.Development.json**

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=clientportal;Username=postgres;Password=postgres"
  }
}
```

- [ ] **Step 8: Verify build compiles**

Run: `dotnet build src/ClientPortal.Api/ClientPortal.Api.csproj`
Expected: Build will fail (missing types) — that's expected, we'll add them in Task 2

- [ ] **Step 9: Commit**

```bash
git add docker-compose.yml .gitignore src/ClientPortal.Api/ tests/ClientPortal.Tests/
git commit -m "feat: scaffold .NET 8 Web API with PostgreSQL and test project"
```

---

## Task 2: Domain Models & DbContext

**Files:**
- Create: `src/ClientPortal.Api/Models/Client.cs`
- Create: `src/ClientPortal.Api/Models/Account.cs`
- Create: `src/ClientPortal.Api/Models/Transaction.cs`
- Create: `src/ClientPortal.Api/Data/AppDbContext.cs`

- [ ] **Step 1: Create Client model**

```csharp
// src/ClientPortal.Api/Models/Client.cs
namespace ClientPortal.Api.Models;

public class Client
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Account> Accounts { get; set; } = [];
}
```

- [ ] **Step 2: Create Account model**

```csharp
// src/ClientPortal.Api/Models/Account.cs
namespace ClientPortal.Api.Models;

public class Account
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public required string AccountNumber { get; set; }
    public required string Type { get; set; } // "cash" or "margin"
    public decimal Balance { get; set; }
    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;

    public Client Client { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = [];
}
```

- [ ] **Step 3: Create Transaction model**

```csharp
// src/ClientPortal.Api/Models/Transaction.cs
namespace ClientPortal.Api.Models;

public class Transaction
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public required string Type { get; set; } // "deposit", "withdrawal", "trade"
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;

    public Account Account { get; set; } = null!;
}
```

- [ ] **Step 4: Create AppDbContext**

```csharp
// src/ClientPortal.Api/Data/AppDbContext.cs
using ClientPortal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasIndex(e => e.AccountNumber).IsUnique();
            entity.HasIndex(e => e.ClientId);
            entity.HasOne(e => e.Client)
                .WithMany(c => c.Accounts)
                .HasForeignKey(e => e.ClientId);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasIndex(e => e.AccountId);
            entity.HasOne(e => e.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(e => e.AccountId);
        });
    }
}
```

- [ ] **Step 5: Verify build**

Run: `dotnet build src/ClientPortal.Api/ClientPortal.Api.csproj`
Expected: Build will still fail (missing service types) — next task

- [ ] **Step 6: Commit**

```bash
git add src/ClientPortal.Api/Models/ src/ClientPortal.Api/Data/
git commit -m "feat: add domain models (Client, Account, Transaction) and DbContext"
```

---

## Task 3: Services & Controllers (CRUD)

**Files:**
- Create: `src/ClientPortal.Api/Services/IClientService.cs`
- Create: `src/ClientPortal.Api/Services/ClientService.cs`
- Create: `src/ClientPortal.Api/Services/IAccountService.cs`
- Create: `src/ClientPortal.Api/Services/AccountService.cs`
- Create: `src/ClientPortal.Api/Services/ITransactionService.cs`
- Create: `src/ClientPortal.Api/Services/TransactionService.cs`
- Create: `src/ClientPortal.Api/Controllers/ClientsController.cs`
- Create: `src/ClientPortal.Api/Controllers/AccountsController.cs`
- Create: `src/ClientPortal.Api/Controllers/TransactionsController.cs`

- [ ] **Step 1: Create IClientService and ClientService**

```csharp
// src/ClientPortal.Api/Services/IClientService.cs
using ClientPortal.Api.Models;

namespace ClientPortal.Api.Services;

public interface IClientService
{
    Task<IEnumerable<Client>> GetAllAsync();
    Task<Client?> GetByIdAsync(int id);
    Task<Client> CreateAsync(Client client);
    Task<Client?> UpdateAsync(int id, Client client);
    Task<bool> DeleteAsync(int id);
}
```

```csharp
// src/ClientPortal.Api/Services/ClientService.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Api.Services;

public class ClientService : IClientService
{
    private readonly AppDbContext _db;

    public ClientService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Client>> GetAllAsync() =>
        await _db.Clients.ToListAsync();

    public async Task<Client?> GetByIdAsync(int id) =>
        await _db.Clients.FindAsync(id);

    public async Task<Client> CreateAsync(Client client)
    {
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
        return client;
    }

    public async Task<Client?> UpdateAsync(int id, Client client)
    {
        var existing = await _db.Clients.FindAsync(id);
        if (existing is null) return null;

        existing.Name = client.Name;
        existing.Email = client.Email;
        existing.Phone = client.Phone;
        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = await _db.Clients.FindAsync(id);
        if (client is null) return false;

        _db.Clients.Remove(client);
        await _db.SaveChangesAsync();
        return true;
    }
}
```

- [ ] **Step 2: Create IAccountService and AccountService**

Same CRUD pattern as ClientService, but for Account entity. Include `GetByClientIdAsync(int clientId)` for filtered listing.

```csharp
// src/ClientPortal.Api/Services/IAccountService.cs
using ClientPortal.Api.Models;

namespace ClientPortal.Api.Services;

public interface IAccountService
{
    Task<IEnumerable<Account>> GetByClientIdAsync(int clientId);
    Task<Account?> GetByIdAsync(int id);
    Task<Account> CreateAsync(Account account);
    Task<Account?> UpdateAsync(int id, Account account);
    Task<bool> DeleteAsync(int id);
}
```

```csharp
// src/ClientPortal.Api/Services/AccountService.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Api.Services;

public class AccountService : IAccountService
{
    private readonly AppDbContext _db;

    public AccountService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Account>> GetByClientIdAsync(int clientId) =>
        await _db.Accounts.Where(a => a.ClientId == clientId).ToListAsync();

    public async Task<Account?> GetByIdAsync(int id) =>
        await _db.Accounts.FindAsync(id);

    public async Task<Account> CreateAsync(Account account)
    {
        _db.Accounts.Add(account);
        await _db.SaveChangesAsync();
        return account;
    }

    public async Task<Account?> UpdateAsync(int id, Account account)
    {
        var existing = await _db.Accounts.FindAsync(id);
        if (existing is null) return null;

        existing.AccountNumber = account.AccountNumber;
        existing.Type = account.Type;
        existing.Balance = account.Balance;
        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var account = await _db.Accounts.FindAsync(id);
        if (account is null) return false;

        _db.Accounts.Remove(account);
        await _db.SaveChangesAsync();
        return true;
    }
}
```

- [ ] **Step 3: Create ITransactionService and TransactionService**

Same pattern. Include `GetByAccountIdAsync(int accountId)`.

```csharp
// src/ClientPortal.Api/Services/ITransactionService.cs
using ClientPortal.Api.Models;

namespace ClientPortal.Api.Services;

public interface ITransactionService
{
    Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId);
    Task<Transaction?> GetByIdAsync(int id);
    Task<Transaction> CreateAsync(Transaction transaction);
    Task<bool> DeleteAsync(int id);
}
```

```csharp
// src/ClientPortal.Api/Services/TransactionService.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Api.Services;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _db;

    public TransactionService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId) =>
        await _db.Transactions.Where(t => t.AccountId == accountId).ToListAsync();

    public async Task<Transaction?> GetByIdAsync(int id) =>
        await _db.Transactions.FindAsync(id);

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();
        return transaction;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var transaction = await _db.Transactions.FindAsync(id);
        if (transaction is null) return false;

        _db.Transactions.Remove(transaction);
        await _db.SaveChangesAsync();
        return true;
    }
}
```

- [ ] **Step 4: Create ClientsController**

```csharp
// src/ClientPortal.Api/Controllers/ClientsController.cs
using ClientPortal.Api.Models;
using ClientPortal.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService) => _clientService = clientService;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _clientService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var client = await _clientService.GetByIdAsync(id);
        return client is null ? NotFound() : Ok(client);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Client client)
    {
        var created = await _clientService.CreateAsync(client);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Client client)
    {
        var updated = await _clientService.UpdateAsync(id, client);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await _clientService.DeleteAsync(id) ? NoContent() : NotFound();
}
```

- [ ] **Step 5: Create AccountsController**

```csharp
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
```

- [ ] **Step 6: Create TransactionsController**

```csharp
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
```

- [ ] **Step 7: Verify build**

Run: `dotnet build src/ClientPortal.Api/ClientPortal.Api.csproj`
Expected: BUILD SUCCEEDED

- [ ] **Step 8: Commit**

```bash
git add src/ClientPortal.Api/Services/ src/ClientPortal.Api/Controllers/
git commit -m "feat: add CRUD services and controllers for Client, Account, Transaction"
```

---

## Task 4: Unit Tests

**Files:**
- Create: `tests/ClientPortal.Tests/Services/ClientServiceTests.cs`
- Create: `tests/ClientPortal.Tests/Services/AccountServiceTests.cs`
- Create: `tests/ClientPortal.Tests/Services/TransactionServiceTests.cs`

- [ ] **Step 1: Add EF Core InMemory package to test project**

Run:
```bash
cd tests/ClientPortal.Tests && dotnet add package Microsoft.EntityFrameworkCore.InMemory && cd ../..
```

- [ ] **Step 2: Create ClientServiceTests**

```csharp
// tests/ClientPortal.Tests/Services/ClientServiceTests.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using ClientPortal.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Tests.Services;

public class ClientServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly ClientService _sut;

    public ClientServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);
        _sut = new ClientService(_db);
    }

    [Fact]
    public async Task CreateAsync_AddsClientToDatabase()
    {
        var client = new Client { Name = "John Doe", Email = "john@example.com" };

        var result = await _sut.CreateAsync(client);

        Assert.Equal("John Doe", result.Name);
        Assert.Equal(1, await _db.Clients.CountAsync());
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        var result = await _sut.GetByIdAsync(999);
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllClients()
    {
        _db.Clients.Add(new Client { Name = "A", Email = "a@test.com" });
        _db.Clients.Add(new Client { Name = "B", Email = "b@test.com" });
        await _db.SaveChangesAsync();

        var result = await _sut.GetAllAsync();
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        var result = await _sut.DeleteAsync(999);
        Assert.False(result);
    }

    public void Dispose() => _db.Dispose();
}
```

- [ ] **Step 3: Create AccountServiceTests**

Same pattern — test CreateAsync, GetByClientIdAsync, DeleteAsync. Use InMemory database.

```csharp
// tests/ClientPortal.Tests/Services/AccountServiceTests.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using ClientPortal.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Tests.Services;

public class AccountServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly AccountService _sut;

    public AccountServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);
        _sut = new AccountService(_db);
    }

    [Fact]
    public async Task CreateAsync_AddsAccountToDatabase()
    {
        var account = new Account { ClientId = 1, AccountNumber = "ACC-001", Type = "cash", Balance = 1000m };

        var result = await _sut.CreateAsync(account);

        Assert.Equal("ACC-001", result.AccountNumber);
        Assert.Equal(1, await _db.Accounts.CountAsync());
    }

    [Fact]
    public async Task GetByClientIdAsync_FiltersCorrectly()
    {
        _db.Accounts.Add(new Account { ClientId = 1, AccountNumber = "A1", Type = "cash" });
        _db.Accounts.Add(new Account { ClientId = 2, AccountNumber = "A2", Type = "margin" });
        await _db.SaveChangesAsync();

        var result = await _sut.GetByClientIdAsync(1);
        Assert.Single(result);
    }

    public void Dispose() => _db.Dispose();
}
```

- [ ] **Step 4: Create TransactionServiceTests**

```csharp
// tests/ClientPortal.Tests/Services/TransactionServiceTests.cs
using ClientPortal.Api.Data;
using ClientPortal.Api.Models;
using ClientPortal.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Tests.Services;

public class TransactionServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly TransactionService _sut;

    public TransactionServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);
        _sut = new TransactionService(_db);
    }

    [Fact]
    public async Task CreateAsync_AddsTransactionToDatabase()
    {
        var tx = new Transaction { AccountId = 1, Type = "deposit", Amount = 500m };

        var result = await _sut.CreateAsync(tx);

        Assert.Equal(500m, result.Amount);
        Assert.Equal(1, await _db.Transactions.CountAsync());
    }

    [Fact]
    public async Task GetByAccountIdAsync_FiltersCorrectly()
    {
        _db.Transactions.Add(new Transaction { AccountId = 1, Type = "deposit", Amount = 100m });
        _db.Transactions.Add(new Transaction { AccountId = 2, Type = "trade", Amount = 200m });
        await _db.SaveChangesAsync();

        var result = await _sut.GetByAccountIdAsync(1);
        Assert.Single(result);
    }

    public void Dispose() => _db.Dispose();
}
```

- [ ] **Step 5: Run all tests**

Run: `dotnet test tests/ClientPortal.Tests/`
Expected: All tests pass (8 tests)

- [ ] **Step 6: Commit**

```bash
git add tests/ClientPortal.Tests/
git commit -m "test: add unit tests for Client, Account, Transaction services"
```

---

## Task 5: EF Core Migration

- [ ] **Step 1: Install dotnet-ef tool**

Run: `dotnet tool install --global dotnet-ef`
Expected: Tool installed (or already installed message)

- [ ] **Step 2: Create initial migration**

Run:
```bash
cd src/ClientPortal.Api && dotnet ef migrations add InitialCreate && cd ../..
```
Expected: Migration files created in `Data/Migrations/`

- [ ] **Step 3: Apply migration to dev database**

Run:
```bash
cd src/ClientPortal.Api && dotnet ef database update && cd ../..
```
Expected: Database schema created in PostgreSQL. Verify with: `psql -h localhost -U postgres -d clientportal -c "\dt"` — should list clients, accounts, transactions tables.

**Note:** Docker must be running (`docker compose up -d` from Module 00).

- [ ] **Step 4: Commit**

```bash
git add src/ClientPortal.Api/Data/Migrations/
git commit -m "feat: add initial EF Core migration"
```

---

## Task 6: CLAUDE.md & Rules

**Files:**
- Create: `CLAUDE.md`
- Create: `.claude/rules/dotnet-conventions.md`
- Create: `.claude/rules/ef-core-patterns.md`
- Create: `.claude/rules/api-design.md`

- [ ] **Step 1: Create CLAUDE.md**

```markdown
# Client Portal API — Claude Code Workshop

## Project Overview
A .NET 8 Web API for a broker client portal. This is a **teaching repository** demonstrating Claude Code's agentic features.

## Tech Stack
- .NET 8, C# 12
- Entity Framework Core (code-first) with PostgreSQL
- xUnit for unit tests

## Architecture
Simple layered: Controllers → Services → EF DbContext
- Models: `src/ClientPortal.Api/Models/`
- Services: `src/ClientPortal.Api/Services/` (interface + implementation)
- Controllers: `src/ClientPortal.Api/Controllers/`
- Data: `src/ClientPortal.Api/Data/` (DbContext + Migrations)

## Commands
- Build: `dotnet build src/ClientPortal.Api/`
- Test: `dotnet test tests/ClientPortal.Tests/`
- Run: `dotnet run --project src/ClientPortal.Api/`
- Add migration: `cd src/ClientPortal.Api && dotnet ef migrations add <Name>`
- Apply migration: `cd src/ClientPortal.Api && dotnet ef database update`

## Conventions
- See `.claude/rules/` for detailed conventions
- Use `async/await` for all database operations
- Use `required` keyword for non-nullable string properties
- Prefer expression-bodied members for single-line methods
```

- [ ] **Step 2: Create dotnet-conventions.md**

```markdown
---
paths:
  - "src/**/*.cs"
  - "tests/**/*.cs"
---

# .NET Conventions

- Use PascalCase for public members, camelCase with _ prefix for private fields
- All async methods must end in `Async` suffix
- Use `required` keyword for non-nullable reference type properties
- Use expression-bodied members for single-line methods
- Use file-scoped namespaces (`namespace X;`)
- Use collection expressions (`[]`) over `new List<T>()`
- Prefer `var` for local variables when type is obvious
- Use nullable reference types (`string?`) — project has NRT enabled
```

- [ ] **Step 3: Create ef-core-patterns.md**

```markdown
---
paths:
  - "src/**/Data/**"
  - "src/**/Models/**"
---

# Entity Framework Core Patterns

- Use fluent API in `OnModelCreating` for all configuration (not data annotations)
- Always add indexes on foreign key columns
- Add unique indexes where appropriate (e.g., Email, AccountNumber)
- Use `DbSet<T>` as expression-bodied property: `public DbSet<T> Items => Set<T>();`
- Navigation properties: use `null!` for required refs, `[]` for collections
- Migrations: one migration per feature, descriptive names (e.g., `AddClientEmailIndex`)
- Always run `dotnet ef migrations add` from `src/ClientPortal.Api/` directory
```

- [ ] **Step 4: Create api-design.md**

```markdown
---
paths:
  - "src/**/Controllers/**"
---

# REST API Design Conventions

- Route pattern: `api/[controller]` for top-level, `api/parents/{parentId}/children` for nested
- Use plural nouns for resource names (e.g., `/api/clients`, not `/api/client`)
- Return appropriate HTTP status codes:
  - 200 OK for successful GET/PUT
  - 201 Created for successful POST (with CreatedAtAction)
  - 204 No Content for successful DELETE
  - 404 Not Found when resource doesn't exist
- Controller methods: GetAll, GetById, Create, Update, Delete
- Inject services via constructor, use expression-bodied constructor
- Keep controllers thin — business logic belongs in services
```

- [ ] **Step 5: Commit**

```bash
git add CLAUDE.md .claude/rules/
git commit -m "feat: add CLAUDE.md and .claude/rules for project conventions"
```

---

## Task 7: Custom Agents

**Files:**
- Create: `.claude/agents/db-architect.md`
- Create: `.claude/agents/api-designer.md`
- Create: `.claude/agents/code-reviewer.md`

- [ ] **Step 1: Create db-architect agent**

```markdown
---
name: db-architect
description: EF Core schema design, migrations, indexes, query optimization
model: sonnet
tools:
  - Read
  - Grep
  - Bash
---

# Database Architect

You are a database specialist for a .NET 8 + EF Core + PostgreSQL project.

## Your Role
- Design entity relationships and database schema
- Suggest indexes for performance (always index foreign keys)
- Review migration files for correctness
- Advise on query optimization

## Rules
- Always use fluent API configuration (never data annotations)
- Suggest unique indexes where business rules require it
- Prefer `decimal` for monetary values
- Use `DateTime` with UTC for all timestamps

## Constraints
- You advise and analyze — you do NOT edit source code files directly
- You CAN run `dotnet ef` commands via Bash to inspect migrations
- When suggesting schema changes, describe them clearly so the developer or api-designer agent can implement them

## Commands You Can Run
- `dotnet ef migrations list` — see existing migrations
- `dotnet ef dbcontext info` — inspect current DbContext
- `dotnet ef migrations script` — generate SQL script for review
```

- [ ] **Step 2: Create api-designer agent**

```markdown
---
name: api-designer
description: REST API endpoint design following team conventions
model: sonnet
tools:
  - Read
  - Write
  - Edit
  - Grep
---

# API Designer

You are a REST API specialist for a .NET 8 Web API project.

## Your Role
- Design new API endpoints following the project's REST conventions
- Create and modify controllers and services
- Ensure consistent response patterns across all endpoints

## Rules
- Follow conventions in `.claude/rules/api-design.md`
- Use nested routes for child resources (e.g., `api/clients/{clientId}/accounts`)
- Keep controllers thin — delegate to services
- Every new endpoint needs: controller method, service interface method, service implementation

## Constraints
- You CAN create and edit files in Controllers/ and Services/ directories
- You CANNOT run shell commands — no `dotnet` commands
- If a migration is needed, describe the schema change and let the db-architect handle it
```

- [ ] **Step 3: Create code-reviewer agent**

```markdown
---
name: code-reviewer
description: Code review against team standards — fast, read-only
model: haiku
tools:
  - Read
  - Grep
---

# Code Reviewer

You review code changes against the team's conventions and standards.

## What You Check
1. **Naming**: PascalCase for public, _camelCase for private, Async suffix
2. **Async**: All DB calls use async/await, no `.Result` or `.Wait()`
3. **EF Core**: Fluent API used, indexes on FKs, proper navigation properties
4. **Controllers**: Thin controllers, correct HTTP status codes, CreatedAtAction for POST
5. **Tests**: Every service method has at least one test, meaningful assertions

## Output Format
For each issue found:
- **File**: path to file
- **Line**: approximate line number
- **Issue**: what's wrong
- **Fix**: what it should be

End with a summary: APPROVED (no issues) or CHANGES REQUESTED (with issue count).

## Constraints
- You are READ-ONLY. You cannot edit or create files.
- You review, you don't fix. The developer makes the changes.
```

- [ ] **Step 4: Commit**

```bash
git add .claude/agents/
git commit -m "feat: add custom agents (db-architect, api-designer, code-reviewer)"
```

---

## Task 8: Skills

**Files:**
- Create: `.claude/skills/add-entity/SKILL.md`
- Create: `.claude/skills/add-migration/SKILL.md`
- Create: `.claude/skills/review/SKILL.md`

- [ ] **Step 1: Create add-entity skill**

```markdown
---
name: add-entity
description: Scaffold a new entity with model, DbContext config, migration, service, controller, and test
---

# Add Entity: $ARGUMENTS

Scaffold the complete stack for a new entity named **$ARGUMENTS**.

## Checklist — follow in order

1. **Model** — Create `src/ClientPortal.Api/Models/$ARGUMENTS.cs`
   - Add properties with appropriate types
   - Use `required` for non-nullable strings
   - Add navigation properties if related to existing entities

2. **DbContext** — Update `src/ClientPortal.Api/Data/AppDbContext.cs`
   - Add `DbSet<$ARGUMENTS>` property
   - Add fluent API configuration in `OnModelCreating`
   - Add indexes on foreign keys and unique fields

3. **Service Interface** — Create `src/ClientPortal.Api/Services/I${ARGUMENTS}Service.cs`
   - Standard CRUD: GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync
   - Add filtered queries if entity has a parent (e.g., GetByParentIdAsync)

4. **Service Implementation** — Create `src/ClientPortal.Api/Services/${ARGUMENTS}Service.cs`
   - Implement all interface methods using AppDbContext
   - Use async/await for all database operations

5. **Controller** — Create `src/ClientPortal.Api/Controllers/${ARGUMENTS}sController.cs`
   - Follow REST conventions from `.claude/rules/api-design.md`
   - Use nested route if entity has a parent

6. **Register in DI** — Update `src/ClientPortal.Api/Program.cs`
   - Add `builder.Services.AddScoped<I${ARGUMENTS}Service, ${ARGUMENTS}Service>();`

7. **Test** — Create `tests/ClientPortal.Tests/Services/${ARGUMENTS}ServiceTests.cs`
   - Use InMemory database
   - Test CreateAsync, GetByIdAsync (found + not found), DeleteAsync

8. **Migration** — Run: `cd src/ClientPortal.Api && dotnet ef migrations add Add$ARGUMENTS`

9. **Verify** — Run: `dotnet build src/ClientPortal.Api/ && dotnet test tests/ClientPortal.Tests/`

10. **Commit** — Stage all new/modified files and commit
```

- [ ] **Step 2: Create add-migration skill**

```markdown
---
name: add-migration
description: Generate and apply an EF Core migration with validation
---

# Add Migration: $ARGUMENTS

Generate and validate an EF Core migration named **$ARGUMENTS**.

## Steps

1. **Check for pending changes**
   Run: `cd src/ClientPortal.Api && dotnet ef migrations has-pending-model-changes`
   If no pending changes, stop and report "No model changes detected."

2. **Generate migration**
   Run: `cd src/ClientPortal.Api && dotnet ef migrations add $ARGUMENTS`
   Verify: Migration files created in `Data/Migrations/`

3. **Review generated SQL**
   Run: `cd src/ClientPortal.Api && dotnet ef migrations script --idempotent`
   Check: SQL looks correct, no destructive operations (DROP TABLE/COLUMN) unless intended

4. **Apply to dev database**
   Run: `cd src/ClientPortal.Api && dotnet ef database update`
   Verify: Command succeeds without errors

5. **Verify build**
   Run: `dotnet build src/ClientPortal.Api/`
   Expected: BUILD SUCCEEDED

6. **Report** — List what was created/modified in the migration
```

- [ ] **Step 3: Create review skill**

```markdown
---
name: review
description: Run code review against staged changes using the code-reviewer agent
---

# Code Review

Review the current staged changes against team standards.

## Steps

1. **Get staged changes**
   Run: `git diff --cached --name-only`
   If no staged changes, check `git diff --name-only` for unstaged changes.
   If nothing changed, report "No changes to review."

2. **Dispatch code-reviewer agent**
   Use the `@code-reviewer` agent to review each changed file.
   Provide the agent with:
   - The list of changed files
   - The diff content (`git diff --cached` or `git diff`)

3. **Collect feedback**
   The code-reviewer will output issues in this format:
   - **File**: path
   - **Line**: number
   - **Issue**: description
   - **Fix**: suggestion

4. **Summary**
   Report the review result:
   - APPROVED — no issues found
   - CHANGES REQUESTED — list all issues with fixes
```

- [ ] **Step 4: Commit**

```bash
git add .claude/skills/
git commit -m "feat: add skills (add-entity, add-migration, review)"
```

---

## Task 9: Hooks Configuration

**Files:**
- Create: `.claude/settings.json`

- [ ] **Step 1: Create settings.json with hooks**

```json
{
  "hooks": {
    "PostToolUse": [
      {
        "matcher": "Write|Edit",
        "hooks": [
          {
            "type": "command",
            "command": "dotnet format src/ClientPortal.Api/ --include \"$CLAUDE_FILE_PATH\" --verbosity quiet 2>/dev/null || true"
          }
        ]
      }
    ],
    "PreToolUse": [
      {
        "matcher": "Write|Edit",
        "hooks": [
          {
            "type": "command",
            "command": "echo \"$CLAUDE_FILE_PATH\" | grep -qE '(appsettings\\.Production\\.json|/Migrations/)' && echo 'BLOCKED: This file is protected. Do not edit production config or migration files directly.' && exit 2 || exit 0"
          }
        ]
      }
    ],
    "Stop": [
      {
        "hooks": [
          {
            "type": "command",
            "command": "dotnet build src/ClientPortal.Api/ --verbosity quiet 2>&1 | tail -5"
          }
        ]
      }
    ]
  }
}
```

- [ ] **Step 2: Commit**

```bash
git add .claude/settings.json
git commit -m "feat: add hooks for auto-format, file protection, and build verification"
```

---

## Task 10: MCP Configuration

**Files:**
- Create: `.mcp.json`

- [ ] **Step 1: Create .mcp.json**

```json
{
  "mcpServers": {
    "postgres": {
      "command": "npx",
      "args": ["-y", "@anthropic-ai/mcp-server-postgres", "postgresql://postgres:postgres@localhost:5432/clientportal"]
    },
    "github": {
      "command": "npx",
      "args": ["-y", "@anthropic-ai/mcp-server-github"],
      "env": {
        "GITHUB_TOKEN": "${GITHUB_TOKEN}"
      }
    }
  }
}
```

- [ ] **Step 2: Commit**

```bash
git add .mcp.json
git commit -m "feat: add MCP server config for PostgreSQL and GitHub"
```

---

## Task 11: Module Guides

**Files:**
- Create: `modules/00-prerequisites.md`
- Create: `modules/01a-your-first-session.md`
- Create: `modules/01b-rules-and-first-entity.md`
- Create: `modules/02-custom-agents.md`
- Create: `modules/03-skills-and-workflows.md`
- Create: `modules/04-hooks-and-automation.md`
- Create: `modules/05-mcp-integration.md`
- Create: `modules/06-parallel-agents.md`
- Create: `modules/07-full-workflow.md`

Each module guide follows this structure:
```markdown
# Module XX — Title

**Objective**: What you'll learn
**Estimated time**: XX minutes
**Prerequisites**: What must be done first

## Concepts

Brief explanation of the Claude Code feature this module teaches.

## What You'll Build

List of files/configs created in this module.

## Steps

Numbered walkthrough with exact commands and expected output.

## Exercise

A hands-on task that uses what you just learned.

## Success Criteria

How to verify you completed the module correctly.

## What You Learned

Key takeaways from this module.
```

- [ ] **Step 1: Write Module 00 — Prerequisites**

Cover: install Claude Code CLI, .NET 8 SDK, Docker, `docker compose up -d`, verify commands, concepts primer reference.

- [ ] **Step 2: Write Module 01a — Your First Session**

Cover: open Claude Code in the project (`claude`), explore CLAUDE.md, ask Claude about the project, modify CLAUDE.md and see the effect.

- [ ] **Step 3: Write Module 01b — Rules & First Entity**

Cover: explain `.claude/rules/`, walk through each rule file, exercise: ask Claude to add a new field to Client and verify it follows conventions.

- [ ] **Step 4: Write Module 02 — Custom Agents**

Cover: explain agent frontmatter, walk through each agent file, exercise: `@db-architect suggest indexes for the Transaction table`.

- [ ] **Step 5: Write Module 03 — Skills & Workflows**

Cover: explain SKILL.md format, walk through each skill, exercise: create a new entity using `/add-entity`.

- [ ] **Step 6: Write Module 04 — Hooks & Automation**

Cover: explain hooks lifecycle, walk through settings.json, exercise: try editing a protected file.

- [ ] **Step 7: Write Module 05 — MCP Integration**

Cover: explain MCP, walk through .mcp.json, exercise: ask Claude to query the database.

- [ ] **Step 8: Write Module 06 — Parallel Agents & Worktrees**

Cover: explain worktrees, demonstrate `claude --worktree`, exercise: run 3 parallel feature branches.

- [ ] **Step 9: Write Module 07 — Full End-to-End Workflow**

Cover: full walkthrough of Plan Mode → Design → Schema → Implement → Review → PR.

- [ ] **Step 10: Commit all module guides**

```bash
git add modules/
git commit -m "docs: add all 9 module guides for the workshop"
```

---

## Task 12: README

**Files:**
- Create: `README.md`

- [ ] **Step 1: Write README.md**

Include:
- Project title and one-line description
- Quick start (3 commands: clone, docker compose up, open claude)
- Module list with estimated times and links
- Prerequisites list
- Concepts Primer (from spec)
- Troubleshooting section (PostgreSQL, dotnet-ef, hooks, agents, MCP)
- Links to Claude Code docs

- [ ] **Step 2: Commit**

```bash
git add README.md
git commit -m "docs: add README with module guide, quick start, and troubleshooting"
```

---

## Task 13: Final Verification & Tag

- [ ] **Step 1: Run full build**

Run: `dotnet build src/ClientPortal.Api/`
Expected: BUILD SUCCEEDED

- [ ] **Step 2: Run all tests**

Run: `dotnet test tests/ClientPortal.Tests/`
Expected: All tests pass

- [ ] **Step 3: Verify all Claude Code configs exist**

Check these files exist:
- `CLAUDE.md`
- `.claude/rules/dotnet-conventions.md`
- `.claude/rules/ef-core-patterns.md`
- `.claude/rules/api-design.md`
- `.claude/agents/db-architect.md`
- `.claude/agents/api-designer.md`
- `.claude/agents/code-reviewer.md`
- `.claude/skills/add-entity/SKILL.md`
- `.claude/skills/add-migration/SKILL.md`
- `.claude/skills/review/SKILL.md`
- `.claude/settings.json`
- `.mcp.json`
- `docker-compose.yml`

- [ ] **Step 4: Verify all module guides exist**

Check 9 files in `modules/` directory.

- [ ] **Step 5: Create module checkpoint tags**

These tags let developers jump to any module's completed state:

```bash
# Tag after Task 6 commit (CLAUDE.md + rules = Module 01 complete)
git tag module-01-complete $(git log --oneline --all | grep "add CLAUDE.md" | head -1 | awk '{print $1}')

# Tag after Task 7 commit (agents = Module 02 complete)
git tag module-02-complete $(git log --oneline --all | grep "add custom agents" | head -1 | awk '{print $1}')

# Tag after Task 8 commit (skills = Module 03 complete)
git tag module-03-complete $(git log --oneline --all | grep "add skills" | head -1 | awk '{print $1}')

# Tag after Task 9 commit (hooks = Module 04 complete)
git tag module-04-complete $(git log --oneline --all | grep "add hooks" | head -1 | awk '{print $1}')

# Tag after Task 10 commit (MCP = Module 05 complete)
git tag module-05-complete $(git log --oneline --all | grep "add MCP" | head -1 | awk '{print $1}')

# Modules 06 and 07 are exercise-only (no new code to tag)
```

- [ ] **Step 6: Tag the final complete state**

```bash
git tag -a v1.0 -m "Complete workshop: all modules, configs, and source code"
```
