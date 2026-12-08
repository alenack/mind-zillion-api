# Project Conventions — Mind Zillion API
- **Backend:** C# ASP.NET Core Web API (`EmployeeManagmentApi`). Controllers live in `/Controllers`, data access in `/Repositories` (e.g., `EmployeeDataRepository.cs`), models in `/Models`, and constants in `/Constants` (`EmployeeConstants.cs`).
- **Database & Data Access:** PostgreSQL (`employee_management`). ALL database operations MUST go through PostgreSQL stored functions/procedures (`fn_*` / `sp_*`) using `Npgsql`. Never write inline SQL queries inside C# repositories or controllers.
- **SQL Scripts:** Stored procedures and functions are maintained in `employee_sp.sql` at the repository root. Soft deletes use the `is_delete` flag.

# Build & Test Commands
- **Build API:** `dotnet build EmployeeManagmentApi.slnx`
- **Run API:** `dotnet run --project EmployeeManagmentApi`
- **Run Unit Tests:** `dotnet test`

# Automated Testing Rules
- **Framework:** Use **xUnit** + **Moq** in `EmployeeManagmentApi.Tests`.
- **Mocking Rule:** Mock the repository interface (`IEmployeeDataRepository`) when unit-testing controllers/services; never hit a live database in unit tests.
- **Test Naming Convention:** `MethodName_Scenario_ExpectedResult` (e.g., `GetEmployeeById_WhenEmployeeDoesNotExist_ReturnsNotFound`).
- **Verification Rule:** Always run `dotnet test` after modifying code or adding tests, and fix all failing tests before finishing. Do not weaken assertions or skip existing tests to force a green build.
