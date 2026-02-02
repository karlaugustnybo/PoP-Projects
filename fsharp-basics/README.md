# F# Basics

Introductory functional programming exercises demonstrating core F# concepts.

## Projects

### Student Grouping (`groups.fsx`)
Algorithms for pairing students:
- **Part A**: Sequential pairing of students 0-99
- **Part B**: Grouping students by study line, then pairing within groups

**Concepts demonstrated:**
- Recursive list processing
- Pattern matching with multiple cases
- `List.groupBy` for categorization
- Tuple construction and deconstruction

### Banking System (`bank.fsx`)
A simple banking simulation with:
- Multiple account types (savings, checking)
- Fund transfers between accounts
- Interest calculation

**Concepts demonstrated:**
- Type aliases for domain modeling
- Immutable data transformations
- Higher-order functions (`List.map`)
- Functional error handling

## Running

```bash
dotnet fsi src/groups.fsx
dotnet fsi src/bank.fsx
```
