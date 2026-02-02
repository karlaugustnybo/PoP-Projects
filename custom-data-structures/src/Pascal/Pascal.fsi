module Pascal

// pascal spec
// Takes a pair of natural numbers n and k, and returns the corresponding binomial coefficient for n choose k
// This should only works for values that dont cause integer overflow. (added)
// The function raises an exception for invalid inputs (n < 0, k < 0, k > n).

// pascal: int * int -> int 
val pascal : (int * int) -> int option

// pascalNoRec spec
// Takes a pair of natural numbers n and k, and returns the corresponding binomial coefficient for n choose k

// pascalNoRec: int * int -> int (included option to account for failwith)
val pascalNoRec : (int * int) -> int option