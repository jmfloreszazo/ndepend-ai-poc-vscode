# NDepend.AI standalone + VS Code / GitHub Copilot CLI

A small .NET 8 sample with intentional technical debt. No Visual Studio IDE required. Windows commands below; install the .NET 8 SDK and .NET 10 runtime (required by NDepend.AI), Git, VS Code and a recent NDepend release with NDepend.AI. License/evaluation and Copilot access required. No credentials in this repository.

## Run (PowerShell, repository root)

```powershell
$nd = 'C:\Tools\NDepend' # change to your actual extracted directory
code .
dotnet --list-sdks
dotnet --list-runtimes
dotnet build LegacyOrders.sln
dotnet test LegacyOrders.sln --no-build
```

Install Copilot CLI if needed: `winget install GitHub.Copilot`; start `copilot` and use `/login` if required. Exit the interactive session before running NDepend.AI. Launch `& "$nd\VisualNDepend.exe"` to register your license or evaluation. No VS extension is necessary.

Create the NDepend project once (omit if already created):

```powershell
& "$nd\NDepend.Console.exe" /CreateProject "$PWD\LegacyOrders.ndproj" "$PWD\LegacyOrders.sln"
& "$nd\NDepend.Console.exe" "$PWD\LegacyOrders.ndproj" /ViewReport
```

Keep the original report separately. Create a Git baseline (if needed `git init`, then `git add .`, `git commit -m "Baseline before NDepend AI"`), then `git switch -c demo/ndepend-ai`. Inspect the baseline issues before choosing a rule/query. Choose a small code smell group, not a query limited to new issues on a fresh baseline. If the analyzer detects no suitable issue, select a real finding or tune a rule explicitly; do not claim a finding before observing it.

```powershell
& "$nd\NDepend.AI.exe" -command fix-issues `
  -ndproj-or-slnx "$PWD\LegacyOrders.ndproj" `
  -aiprovider CopilotCLI -max-issues 5 -no-coverage-phase
```

Follow the interactive prompts to choose the issue query, models and allow source sharing if acceptable. No automatic `-share-src` or `-no-pause` is used. NDepend.AI automatically registers its bundled MCP server. Tests remain enabled. The cap is an upper bound, not a promise of five corrections. The coverage generation phase is disabled to keep the first demo narrow. Review the report and git diff:

```powershell
git status --short
git diff
dotnet test LegacyOrders.sln
& "$nd\NDepend.Console.exe" "$PWD\LegacyOrders.ndproj" /ViewReport
```

## VS Code tasks

Terminal > Run Task: run 01, 02, create the .ndproj once as above, then 03, 04, 05. Enter your actual installation directory when prompted. Keep a clean branch. Review changed files including new/untracked ones. Preserve the AI Assistant report before any subsequent analysis.

## Expected evidence (not measured results)

Record the selected rule/query, target issues, fixed/suppressed/pending/new issues, build/test outcome, human review decisions, agent/model, duration and actual provider spend when available. Coverage needs a separate configured coverage run and test assembly analysis. Neither a passing suite nor static analysis proves behavioral equivalence.

## References

- https://www.ndepend.com/docs/ndepend-ai
- https://www.ndepend.com/docs/ndepend-console
- https://www.ndepend.com/docs/mcp-server
- https://docs.github.com/en/copilot/get-started/cli-quickstart

The solution and tasks were checked structurally; the authoring environment has no .NET SDK or NDepend installation, so no compilation, test execution or actual NDepend.AI run has been verified here.
