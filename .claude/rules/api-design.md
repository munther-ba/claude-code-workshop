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
