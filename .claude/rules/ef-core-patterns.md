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
