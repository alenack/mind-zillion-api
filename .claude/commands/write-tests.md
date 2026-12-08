Write comprehensive unit tests for `$ARGUMENTS` following all conventions in `CLAUDE.md`:
1. Cover happy paths, validation errors, null/empty inputs, and not-found/failure edge cases.
2. Follow the exact test naming convention (`MethodName_Scenario_ExpectedResult`).
3. Do not modify or weaken any existing passing tests.
4. Run `dotnet test` after writing the tests and fix any compilation or assertion failures until everything passes.
