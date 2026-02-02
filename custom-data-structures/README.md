# Custom Data Structures

Implementation of fundamental data structures and algorithms in F#.

## Projects

### MyList
A generic linked list implementation without using F#'s built-in List module.

**Operations:**
- `take n list` - Returns first n elements
- `drop n list` - Returns list without first n elements  
- `length list` - Returns element count
- `map f list` - Applies function to all elements

**Files:**
- `MyList.fs` - Implementation
- `MyList.fsi` - Interface/signature file
- `MyListExamples.fsx` - Usage examples

### Pascal's Triangle
Two implementations for computing binomial coefficients:

1. **Recursive** (`pascal`): Direct recursive formula C(n,k) = C(n-1,k-1) + C(n-1,k)
2. **Dynamic Programming** (`pascalNoRec`): Bottom-up with memoization using arrays

**Files:**
- `Pascal.fs` - Implementation
- `Pascal.fsi` - Interface/signature file
- `PascalTest.fsx` - Property-based tests

## Running

```bash
# MyList examples
cd src/MyList
dotnet fsi MyListExamples.fsx

# Pascal tests
cd src/Pascal
dotnet fsi PascalTest.fsx
```

## Testing

`PascalTest.fsx` verifies two mathematical properties:
1. **Property One**: C(n,0) = C(n,n) = 1
2. **Property Two**: C(n,k) = C(n-1,k-1) + C(n-1,k)
