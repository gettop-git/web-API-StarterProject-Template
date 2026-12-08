---
name: csharp-xunit
description: 'xUnit best practices and the test list for this Web API, with unit and integration tests. Use whenever the user asks to write, run or fix tests.'
---

# XUnit Best Practices

Your goal is to help write clear, effective unit and integration tests for this Web API with xUnit and Moq.

## Project Setup

- Use one test project: `web-api.Tests`, added to `web-api.slnx`
- Create it with `dotnet new xunit`, which adds Microsoft.NET.Test.Sdk, xunit and xunit.runner.visualstudio
- Add only one more package: `Moq`
- Reference the projects `web-api`, `Services`, `Repositories`, `DTO` and `Entities`
- Add `<FrameworkReference Include="Microsoft.AspNetCore.App" />` to the test project, so controller types (`OkObjectResult`, `IConfiguration`, `NullLogger`) are available. This is part of .NET, not a NuGet package.
- AutoMapper and Entity Framework come through the project references, so they need no package either
- Run tests with `dotnet test`

## Test Structure

- Name test classes after the class they test (e.g., `UserServiceTests` for `UserService`)
- Name tests `MethodName_Scenario_ExpectedBehavior` (e.g., `Post_WeakPassword_ReturnsBadRequest`)
- Follow the Arrange-Act-Assert pattern
- Use `[Fact]` for a single case
- Make tests `async Task` and use `await`, never `.Result`
- Use the constructor for setup and `IDisposable.Dispose()` for teardown
- Use `IClassFixture<T>` for setup shared by the tests of one class
- Use `ICollectionFixture<T>` for setup shared by several classes (the test database)

## Standard Tests

- Each test checks one behavior
- Assert only what that behavior needs
- Tests are independent and can run in any order
- Every test class also covers edge cases: empty, null, zero/negative, very long input, and errors from the layer below
- Show each test file to the user and wait for approval before writing it

## Data-Driven Tests

- Use `[Theory]` with `[InlineData]` when only the input changes
- Use `[MemberData]` when the input is an object or a list
- Give parameters clear names (e.g., `password`, `expectedScore`)

## Assertions

- `Assert.Equal` for values
- `Assert.Null` / `Assert.NotNull` for missing or found results
- `Assert.IsType<T>` for controller results (e.g., `OkObjectResult`, `NoContentResult`, `NotFoundResult`)
- `Assert.Empty` / `Assert.Contains` / `Assert.All` for collections
- `Assert.ThrowsAsync<T>` for exceptions
- Actions return `ActionResult<T>`: the status is in `.Result`, e.g. `Assert.IsType<OkObjectResult>(response.Result)`, and the body is in `((OkObjectResult)response.Result).Value`

## Mocking and Isolation

- Use Moq to mock the layer below the class under test:
  - Service tests mock the repositories (`Mock<IUserRepository>`)
  - Controller tests mock the service (`Mock<IUserService>`)
- Do not mock AutoMapper; use the real profile through `TestMapper.Create()` (in `Helpers/`), so the mapping is tested too
- Password score in controller tests: set it on the mock, e.g. `_userService.Setup(s => s.CheckPassword(It.IsAny<string>())).Returns(4)`
- `IConfiguration` for `UsersController`: `new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["password"] = "3" }).Build()`
- `ILogger<T>`: `NullLogger<T>.Instance`
- Use `Verify` only when the call itself is the behavior (e.g., a weak password never reaches `AddUser`)

## Test Organization

- Unit tests: one class is tested alone, with mocks. No database.
- Integration tests: the real controller, service and repository work together against a real test database. No mocks.
- Mark classes with `[Trait("Category", "Unit")]` or `[Trait("Category", "Integration")]`
- Run one kind with `dotnet test --filter Category=Unit`

```
web-api.Tests/
  Helpers/
    TestMapper.cs
  Unit/
    Services/      UserServiceTests, ProductsServiceTests, CategoriesServiceTests, OrderServiceTests
    Controllers/   UsersControllerTests, ProductsControllerTests, CategoriesControllerTests,
                   OrdersControllerTests, PasswordsControllerTests
    MapperTests.cs
  Integration/
    DatabaseFixture.cs, IntegrationTestBase.cs
    UserIntegrationTests, ProductsIntegrationTests, CategoriesIntegrationTests, OrderIntegrationTests
```

---

# Additions for This Project

These sections are not in the general xUnit guide. They cover what is specific to this API.

## Integration Test Database

Why: integration tests must check that the real SQL queries work, so they need a real database, but never the real data.

- A separate database, `MyStorDB_Tests` on `localhost`. Never `MyStorDB` and never `srv2\pupils`.
- `DatabaseFixture` builds it once per test run with `EnsureDeleted()` + `EnsureCreated()`, which creates the tables from `MyStorDBContext`, and deletes it at the end.
- `IntegrationTestBase` opens a transaction for each test and throws it away in `Dispose()`, so every test starts with empty tables.
- Each test adds only the rows it needs with `SaveSeedAsync(...)`, which also clears what EF remembers, so the code under test reads from the database.
- All integration classes use `[Collection(DatabaseCollection.Name)]`, so they never run at the same time on the same tables.
- Never assume an Id value (e.g., `1`). Use the Id that EF gave the saved row.
- SQL Server must run on `localhost`. Without it, only the unit tests can run.

## What These Tests Do Not Cover

Why: the tests call controller methods directly, without starting the web server (that would need another package).

- Model validation (`[EmailAddress]`, `[Required]` on the DTOs) does not run, so a wrong email is not tested.
- Routes, query-string binding and JSON are not tested.
- Check these by hand in Swagger or `web-api/web-api.http`.

## Decisions to Keep

- **Lecturer's status codes:** a missing user or order, and a failed login, return **204 No Content**, not 404 / 401. Tests expect `NoContentResult` for these cases. Products still return 404.
- **Paging:** `position` / `skip` are not implemented yet. `Get_SecondPage_ReturnsOnlyThatPage` is marked `Skip`; remove the `Skip` when paging is implemented.
- **An order must have items, an existing user and existing products**, otherwise 400.
- When a test fails, do not change the test to match the code. Explain the problem to the user and ask whether to fix the code or skip the test.

---

# Test List

## Unit Tests

### UserServiceTests
- `GetUserById_ExistingId_ReturnsUser`
- `GetUserById_MissingId_ReturnsNull`
- `GetUserById_ZeroOrNegativeId_ReturnsNull` (Theory)
- `AddUser_ValidUser_ReturnsSavedUser`
- `AddUser_EmailLongerThan50Chars_ReturnsNullAndDoesNotSave`
- `AddUser_EmailExactly50Chars_IsSaved`
- `AddUser_RepositoryThrows_ExceptionIsNotSwallowed`
- `UserLogIn_CorrectCredentials_ReturnsUser`
- `UserLogIn_WrongCredentials_ReturnsNull`
- `UpdateUserById_ValidUser_ReturnsUpdatedUser`
- `UpdateUserById_MissingId_ReturnsNullAndDoesNotUpdate`
- `CheckPassword_WeakPassword_ReturnsLowScore` (Theory)
- `CheckPassword_StrongPassword_ReturnsHighScore` (Theory)
- `CheckPassword_EmptyPassword_ReturnsZero`
- `CheckPassword_NullPassword_ReturnsZero`
- `CheckPassword_OnlySpaces_ReturnsLowScore`
- `CheckPassword_HebrewPassword_ReturnsScoreBetween0And4` (Theory)
- `CheckPassword_VeryLongPassword_ReturnsScoreBetween0And4`

### ProductsServiceTests
- `GetAllProducts_WithFilters_PassesFiltersToRepository`
- `GetAllProducts_ReturnsRepositoryResult`
- `GetAllProducts_NullCategories_PassesNullToRepository`
- `GetAllProducts_MinPriceAboveMaxPrice_PassesValuesAsIs`
- `GetAllProducts_RepositoryReturnsEmpty_ReturnsEmpty`
- `GetProduct_ExistingId_ReturnsProduct`
- `GetProduct_MissingId_ReturnsNull`

### CategoriesServiceTests
- `GetAllCategories_ReturnsAllCategories`
- `GetAllCategories_NoCategories_ReturnsEmpty`
- `GetAllCategories_RepositoryThrows_ExceptionIsNotSwallowed`

### OrderServiceTests
- `AddOrder_ValidOrder_ReturnsSavedOrder`
- `AddOrder_WithoutItems_ReturnsNullAndDoesNotSave`
- `AddOrder_UnknownUser_ReturnsNullAndDoesNotSave`
- `AddOrder_UnknownProduct_ReturnsNullAndDoesNotSave`
- `AddOrder_RepositoryThrows_ExceptionIsNotSwallowed`
- `GetOrderById_ExistingId_ReturnsOrder`
- `GetOrderById_MissingId_ReturnsNull`

### UsersControllerTests
- `Get_ExistingId_ReturnsOkWithUserDTOResponse`
- `Get_MissingId_ReturnsNoContent`
- `Get_ZeroOrNegativeId_ReturnsNoContent` (Theory)
- `Post_StrongPassword_ReturnsCreatedAtGet`
- `Post_StrongPassword_PassesMappedUserToService`
- `Post_WeakPassword_ReturnsBadRequest`
- `Post_WeakPassword_DoesNotAddUser`
- `Post_ScoreEqualToConfiguredMinimum_ReturnsCreated`
- `Post_ScoreBelowConfiguredMinimum_ReturnsBadRequest`
- `Post_NoPasswordSetting_UsesMinimumOf3`
- `Post_ServiceReturnsNull_ReturnsBadRequest`
- `Login_CorrectCredentials_ReturnsOkWithUserDTOResponse`
- `Login_CorrectCredentials_PassesEmailAndPasswordToService`
- `Login_WrongCredentials_ReturnsNoContent`
- `Put_StrongPassword_ReturnsOkWithUpdatedUser`
- `Put_StrongPassword_PassesIdToService`
- `Put_WeakPassword_ReturnsBadRequest`
- `Put_WeakPassword_DoesNotUpdateUser`
- `Put_ScoreBelowConfiguredMinimum_ReturnsBadRequest`
- `Put_MissingId_ReturnsNoContent`

### ProductsControllerTests
- `Get_ReturnsOkWithProductDTOs`
- `Get_WithFilters_PassesFiltersToService`
- `Get_NoProducts_ReturnsOkWithEmptyList`
- `GetById_ExistingId_ReturnsOkWithProductDTO`
- `GetById_MissingId_ReturnsNotFound`
- `GetById_ZeroOrNegativeId_ReturnsNotFound` (Theory)

### CategoriesControllerTests
- `Get_ReturnsOkWithCategoryDTOs`
- `Get_NoCategories_ReturnsOkWithEmptyList`

### OrdersControllerTests
- `GetById_ExistingId_ReturnsOkWithOrderDTOResponse`
- `GetById_MissingId_ReturnsNoContent`
- `Post_ValidOrder_ReturnsCreatedAtGet`
- `Post_ValidOrder_PassesItemsToService`
- `Post_ServiceReturnsNull_ReturnsBadRequest`

### PasswordsControllerTests
- `Post_ReturnsOkWithServiceScore` (Theory)
- `Post_EmptyPassword_ReturnsZero` (Theory)

### MapperTests
- `Configuration_IsValid`
- `Product_ToProductDTO_MapsAllFields`
- `Product_WithoutCategory_ToProductDTO_CategoryNameIsNull`
- `EmptyProductList_ToProductDTOList_ReturnsEmptyList`
- `Category_ToCategoryDTO_MapsIdAndName`
- `UserDTORequest_ToUser_MapsAllFields`
- `User_ToUserDTOResponse_MapsAllFields`
- `UserDTOResponse_DoesNotExposePassword`
- `LogInUserDTO_ToUserin_MapsEmailAndPassword`
- `OrderDTORequest_ToOrder_MapsOrderItems`
- `OrderDTORequest_ToOrder_MapsUserId`
- `OrderDTORequest_EmptyItems_ToOrder_HasNoItems`
- `OrderDTORequest_NullItems_ToOrder_HasEmptyItemList`
- `Order_ToOrderDTOResponse_MapsIdAndProductNames`
- `Order_WithoutUser_ToOrderDTOResponse_UserIdIsZero`
- `OrderItem_WithoutProduct_ToOrderItemDTOResponse_ProductNameIsNull`
- `NullOrder_ToOrderDTOResponse_ReturnsNull`

## Integration Tests

### UserIntegrationTests
- `Post_StrongPassword_SavesUserToDatabase`
- `Post_WeakPassword_DoesNotSaveUser`
- `Post_EmailLongerThan50Chars_ReturnsBadRequest`
- `Get_ExistingId_ReturnsUserFromDatabase`
- `Get_MissingId_ReturnsNoContent`
- `Login_CorrectCredentials_ReturnsOkWithUser`
- `Login_WrongPassword_ReturnsNoContent`
- `Login_UnknownEmail_ReturnsNoContent`
- `Login_PasswordInDifferentCase_DoesNotLogIn`
- `Put_ExistingId_SavesChanges`
- `Put_MissingId_ReturnsNoContent`

### ProductsIntegrationTests
- `Get_NoFilters_ReturnsAllSortedByPrice`
- `Get_NoFilters_ReturnsCategoryNameForEveryProduct`
- `Get_ByName_ReturnsMatchingProducts`
- `Get_ByDescription_ReturnsMatchingProducts`
- `Get_ByPriceRange_ReturnsProductsInRangeIncludingBounds` (Theory)
- `Get_MinPriceAboveMaxPrice_ReturnsEmptyList`
- `Get_BySingleCategory_ReturnsOnlyThatCategory`
- `Get_ByMultipleCategories_ReturnsAllOfThem`
- `Get_UnknownCategory_ReturnsEmptyList`
- `Get_CombinedFilters_AppliesAllOfThem`
- `Get_NoMatch_ReturnsEmptyList`
- `Get_NullCategories_ReturnsAll`
- `Get_SecondPage_ReturnsOnlyThatPage` (Skip: paging not implemented yet)
- `GetById_ExistingId_ReturnsProductDTOWithCategoryName`
- `GetById_MissingId_ReturnsNotFound`

### CategoriesIntegrationTests
- `Get_ReturnsSavedCategories`
- `Get_EmptyTable_ReturnsEmptyList`

### OrderIntegrationTests
- `Post_WithItems_SavesOrderAndItems`
- `Post_WithoutItems_ReturnsBadRequestAndDoesNotSave`
- `Post_UnknownProduct_ReturnsBadRequest`
- `Post_UnknownUser_ReturnsBadRequest`
- `GetById_ExistingId_ReturnsOrderWithItems`
- `GetById_MissingId_ReturnsNoContent`
