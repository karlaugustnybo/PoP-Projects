/// Custom Linked List Implementation
/// 
/// A generic linked list data structure implementing common list operations
/// without using F#'s built-in List module.
/// 
/// Demonstrates:
/// - Discriminated unions for data modeling
/// - Recursive algorithms
/// - Generic type parameters
/// - Tail-recursive patterns

module MyList

type 'a MyList = Empty | Something of 'a * 'a MyList

let rec take n (list: 'a MyList) =
    match n, list with
    | _, Empty -> Empty
    | n, _ when n <= 0 -> Empty
    | n, Something (x, xs) -> Something (x, take (n - 1) xs)


let rec drop n (list: 'a MyList) =
    match n, list with
    | _, Empty -> Empty
    | n, _ when n <= 0 -> list
    | n, Something (x, xs) -> drop (n - 1) xs


let rec length (list: 'a MyList) = 
    match list with
    | Empty -> 0
    | Something (x, xs) -> 1 + length xs


let rec map (f: 'a -> 'b) (list: 'a MyList) : 'b MyList =
    match list with
    | Empty -> Empty
    | Something (x, xs) -> Something (f x, map f xs)
