# Ember

Chess engine in C# / .NET 10. See `README.md` for layout, status and roadmap.

- Build: `dotnet build` (warnings are errors)
- Test: `dotnet test`
- Engine logic goes in `src/Ember.Core`; `src/Ember` is only the console entry point.
- Verify move generation changes with perft against known node counts.
- Shared MSBuild settings live in `Directory.Build.props`, not in each `.csproj`.
