# Coding rules

These rules apply to every piece of code written in this project.

## Approval
- Do not change code or config files without the user's approval. Show the proposed change first and wait for a yes.

## REST API principles
- Resource-based, plural routes: `api/products`, `api/products/{id}`. No verbs in routes (not `api/getProducts`).
- Use the HTTP verb that matches the action: GET reads, POST creates, PUT replaces, DELETE removes.
- Return the correct status code:
  - 200 OK: successful read or update.
  - 201 Created: successful create, via `CreatedAtAction` with the new resource's id.
  - 204 No Content: successful delete.
  - 400 Bad Request: invalid input.
  - 404 Not Found: the requested resource does not exist.
  - Lecturer's exception: `GET`/`PUT api/users/{id}` and `GET api/orders/{id}` for a missing id, and a failed `POST api/users/login`, return 204 No Content (not 404 / 401). Keep this as is.
- Controllers take and return DTOs, never entities.

## Clean code
- Clear, descriptive names for classes, methods and variables.
- Small methods that each do one thing.
- No dead or commented-out code.
- No duplicated logic: extract shared code instead of copying it.
- Private fields are named `_name` and injected through the constructor.
- Use `async`/`await` for every database or I/O call.
- Do not change unrelated code; if you notice a problem elsewhere, mention it instead of fixing it.

## New endpoints
- To add a new endpoint, use the `new-endpoint` skill (`.claude/skills/new-endpoint/SKILL.md`).
