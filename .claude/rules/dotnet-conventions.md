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
