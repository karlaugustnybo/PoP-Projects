# Political Simulation

An object-oriented simulation modeling social interactions between participants with varying political views and personality types.

## Overview

Participants interact randomly, and their political views shift based on:
- Their personality type
- Whether they "match" with the other participant
- Their influenceability coefficient

## Participant Types

| Type | Matching Behavior | Interaction Effect |
|------|------------------|-------------------|
| **Normal** | Matches with similar views (>50% similarity) | Moves toward matches, away from non-matches |
| **Moderate** | Same as Normal | Always moves toward political center (0.5) |
| **Extremist** | Only matches with very similar views (>90%) | Resistant to influence from matches |
| **Contrarian** | Matches with opposing views | Always moves away from others |

## Visualization

The simulation displays:
- Participants arranged in a circle
- Edges connecting "matched" participants
- Color coding: Blue (>0.5 political view) vs Red (<0.5)
- Real-time statistics: mean and standard deviation of views

## Dependencies

- [DIKU.Canvas](https://nuget.org/packages/DIKU.Canvas) - 2D graphics
- [DIKU.Graph](https://nuget.org/packages/DIKU.Graph) - Graph data structures

## Running

```bash
cd src/meetUp
dotnet run
```

Or run the examples:
```bash
dotnet fsi meetUpExamples.fsx
```

## Files

- `meetUp.fs` - Main implementation
- `meetUp.fsi` - Interface with XML documentation
- `meetUpExamples.fsx` - Interactive examples and tests
