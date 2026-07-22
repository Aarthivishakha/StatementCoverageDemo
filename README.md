# Statement Coverage Demo

Technique: **Statement Coverage**

Metrics demonstrated:
- Statement Coverage % (`line-rate`)
- Coverage gap analysis (untested lines)
- Dead / unreachable-from-tests code identification

## Run

```powershell
cd StatementCoverageDemo
dotnet test --collect:"XPlat Code Coverage"
```

Open `TestResults/**/coverage.cobertura.xml` and check:
- `line-rate` for Statement Coverage %
- Lines with `hits="0"` for gaps (`Multiply`, `Divide`, parts of `Describe`)

## Expected gaps before adding more tests

- `Multiply` — never called
- `Divide` — never called
- `Describe` negative/zero branches — only positive path tested
