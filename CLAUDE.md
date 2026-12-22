# Ember

Chess engine in C# / .NET 10. See `README.md` for layout, status and roadmap.

- Build: `dotnet build` (warnings are errors)
- Test: `dotnet test`
- Engine logic goes in `src/Ember.Core`; `src/Ember` is only the console entry point.
- Verify move generation changes with perft against known node counts.
- Shared MSBuild settings live in `Directory.Build.props`, not in each `.csproj`.

## Working style

The goal is that the user understands every part of the engine, not only that it works.
Speed matters less than their mental model.

1. **Design before code.** For each roadmap item, start by proposing the design in a
   few lines: the types, what each one is responsible for, the invariants, and which
   files change. Wait for their agreement before writing code.
2. **Small slices.** One concept per change, small enough to read in a few minutes.
   Each slice ends with `dotnet build` and `dotnet test` passing. If a change grows
   past that, stop and split it.
3. **The user writes the core, Claude supports.** For the central pieces (board
   representation, make/unmake, move generation, search), the user writes the code and
   Claude reviews it, gives hints, or writes the tests and scaffolding. Claude writes
   the core only when asked to.
4. **Walk through every change.** After a slice, explain the diff in reading order:
   where to start, how data flows, and what is not obvious. Point to `file:line`.
5. **Explain it back.** Before a slice counts as done, the user summarizes how it works in
   their own words. Claude corrects gaps instead of agreeing.
6. **Keep `docs/ARCHITECTURE.md` current.** It holds the main types, their
   invariants, how they connect, and a short log of decisions with the reason for
   each (e.g. why bitboards over a mailbox). The user writes the entries and Claude checks
   them against the code. Read it at the start of each session.
