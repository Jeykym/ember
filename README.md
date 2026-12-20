# Ember

A chess engine written in C# on .NET 10.

**Status:** empty project, no chess logic yet.

## Layout

- `src/Ember.Core`: engine library
- `src/Ember`: console executable
- `tests/Ember.Tests`: xUnit tests

## Commands

```powershell
dotnet build
dotnet test
dotnet run --project src/Ember
```

## Roadmap

- [ ] Board representation and FEN parsing
- [ ] Legal move generation, verified with perft
- [ ] Simple search and evaluation
- [ ] UCI support, to play in a chess GUI
