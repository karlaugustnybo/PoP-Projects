module MyList

type 'a MyList = Empty | Something of 'a * 'a MyList

// All the functions below are only defined for values that dont cause overflow.

// Take the first n (int) elements of a list ('a MyList) and return a new list ('a MyList).
// Integers <= 0 result in an empty MyList.
// If n is greater than the length of the list, returns the entire list.
val take : int -> 'a MyList -> 'a MyList

// Takes an integer n and a list ('a MyList), and returns a list ('a MyList) without the first n elements of the original list.
// Integers <= 0 result in the original MyList.
// If n is greater than the length of the list, returns Empty.
val drop : int -> 'a MyList -> 'a MyList

// Takes a list ('a' MyList) and returns the number of elements in the list as a integer.
val length : 'a MyList -> int

// Map a function f ('a -> 'b) over all elements of a list ('a MyList) and return a new list ('b MyList).
val map : ('a -> 'b) -> 'a MyList -> 'b MyList

