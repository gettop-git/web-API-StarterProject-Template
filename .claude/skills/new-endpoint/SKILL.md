---
name: new-endpoint
description: Step-by-step workflow for adding a new endpoint or resource to this ASP.NET Core Web API (controller, service, repository, DTO, AutoMapper, DI). Use this whenever the user asks to add, create or extend an endpoint, controller, API route or CRUD action, for example "add an endpoint for Reviews", "add GET by category to products" or "I need a DELETE for orders", even if they don't say "endpoint".
---

# Adding a new endpoint

This API is layered: Controller -> Service -> Repository -> EF Core (`MyStorDBContext`), with DTO records at the API boundary mapped by AutoMapper. A new endpoint usually touches every layer, so follow these steps in order.

## Step 1: Plan the DTO with the user (stop here)

The user wants to design every DTO together, so do not write any code before this step is finished.

1. Read the relevant entity in `Entities/` and the existing DTOs in `DTO/` for that resource.
2. Propose the DTOs as C# positional records, following the existing convention:
   - `XDTORequest`: input for POST/PUT. No `Id`, no server-computed fields.
   - `XDTOResponse`: output. Includes `Id`, and names from related tables (e.g. `CategoryName`) instead of whole nested entities.
3. For each field, say briefly why it is included or left out (e.g. "Password is not in the response").
4. Ask the user to approve or change the DTO, and wait for their answer.

If an existing DTO already fits, propose reusing it, and still ask.

## Step 2: Show the full plan and get approval

The user approves every code change. List the files you will create or edit and show the code for each, then wait for approval before writing anything.

## Step 3: Write the layers

### Repository (`Repositories/`)
- Add the method to `IXRepository` and implement it in `XRepository`.
- Inject `MyStorDBContext` through the constructor into a private field `_context`.
- Use async EF Core calls: `ToListAsync`, `FirstOrDefaultAsync`, `FindAsync`, `AddAsync`, `SaveChangesAsync`. Return `Task<T>`.
- Use `.Include(...)` when the response DTO needs data from a related table.

### Service (`Services/`)
- Add the method to `IXService` and implement it in `XService`, injecting `IXRepository`.
- Business rules and validation go here, not in the controller or repository.
- `async`/`await` whenever the method awaits a repository call.

### Controller (`web-api/Controllers/`)
- `[Route("api/[controller]")]`, `[ApiController]`, plural resource name.
- Inject `IXService` and `IMapper` into private fields (`_service`, `_mapper`).
- Actions are `async Task<ActionResult<XDTOResponse>>` (or `IEnumerable<...>`).
- Follow REST:

| Action | Verb + route | Success | Failure |
|---|---|---|---|
| Get all | `GET api/x` | 200 `Ok(list)` | 200 with an empty list |
| Get by id | `GET api/x/{id}` | 200 `Ok(dto)` | 404 `NotFound()` |
| Create | `POST api/x` | 201 `CreatedAtAction(nameof(Get), new { id }, dto)` | 400 `BadRequest(...)` |
| Update | `PUT api/x/{id}` | 200 `Ok(dto)` or 204 `NoContent()` | 404 / 400 |
| Delete | `DELETE api/x/{id}` | 204 `NoContent()` | 404 `NotFound()` |

- Map request DTO -> entity before calling the service, and entity -> response DTO before returning. Never return entities from a controller.

## Step 4: AutoMapper (`web-api/Mapper.cs`)

- Add a `CreateMap<Entity, XDTORequest>().ReverseMap()` and a `CreateMap<Entity, XDTOResponse>().ReverseMap()` for each new DTO.
- DTOs are positional records, so map derived fields with `ForCtorParam`, for example:
  `.ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName))`.

## Step 5: Register with DI (`web-api/Program.cs`)

For a new resource, register both layers with transient lifetime, next to the existing registrations:

```csharp
builder.Services.AddTransient<IXRepository, XRepository>();
builder.Services.AddTransient<IXService, XService>();
```

Skip this if the repository and service are already registered.

## Step 6: Check

- Run `dotnet build web-api.slnx` and fix any errors.
- Tell the user which files changed and which routes were added, and suggest a request to try in Swagger or `web-api/web-api.http`.

## Clean code throughout

Clear names, short single-purpose methods, no commented-out code, no duplicated logic, consistent `_field` naming. Do not change unrelated code; if you notice a problem elsewhere, mention it instead of fixing it.
