# Programming Portfolio

A collection of programming projects demonstrating proficiency in functional programming (F#) and Python. These are things i built during my Programming and Problem Solving course at the University of Copenhagen.

## Projects

### [F# Basics](./fsharp-basics/)
Functional programming fundamentals including recursive list processing, pattern matching, and higher-order functions. Features a student grouping algorithm and a banking system simulation.

### [Custom Data Structures](./custom-data-structures/)
Implementation of fundamental data structures from scratch:
- **MyList**: A generic linked list with take, drop, length, and map operations
- **Pascal's Triangle**: Both recursive and dynamic programming solutions for binomial coefficients

### [Political Simulation](./political-simulation/)
An object-oriented simulation modeling how people with different personality types interact and influence each other's political views. Features graphical visualization using Canvas.

### [Python Algorithms](./python-algorithms/)
Data analysis and graph algorithms in Python:
- **Flight Analysis**: Querying and analyzing flight data from CSV files
- **Graph Coloring**: Greedy algorithm for the map coloring problem

## Technologies

- **F#** (.NET 9.0) - Functional-first programming
- **Python 3** - Scripting and algorithms
- **DIKU.Canvas** - 2D graphics library for F#
- **DIKU.Graph** - Graph data structure library

## Running the Code

### F# Projects
```bash
# For .fsx script files
dotnet fsi <filename>.fsx

# For project files
cd <project-directory>
dotnet build
dotnet run
```

### Python Projects
```bash
python3 <filename>.py
```

## Testing

Each project includes test files demonstrating:
- Property-based testing
- Boundary value analysis
- Example-based testing

See individual project READMEs for details.
