/// Student Grouping Algorithm
/// 
/// Demonstrates functional programming concepts:
/// - Recursive list processing
/// - Pattern matching
/// - List.groupBy higher-order function
/// - Tuple data structures

// =============================================================================
// Part A: Simple Sequential Pairing
// Pairs students 0-99 sequentially: (0,1), (2,3), (4,5), ...
// =============================================================================

let studentsNoLine = [0..99]

let rec pairUp (lst: int list) =
    match lst with
    | [] -> []
    | [_] -> []
    | first::(second::tail) -> (first, second) :: pairUp tail

let pairs = pairUp studentsNoLine

let result1 = pairs
printfn "Result 1: %A" result1


// =============================================================================
// Part B: Pairing by Study Line
// Groups students by their assigned study line, then pairs within each group
// =============================================================================


// this is the list we are given (line * studentID)
let students = [(4, 0); (3, 1); (3, 2); (1, 3); (4, 4); (3, 5); (2, 6); (1, 7); (4, 8);
   (3, 9); (2, 10); (1, 11); (4, 12); (3, 13); (1, 14); (4, 15); (3, 16);
   (2, 17); (1, 18); (4, 19); (3, 20); (2, 21); (1, 22); (4, 23); (3, 24);
   (1, 25); (4, 26); (3, 27); (2, 28); (1, 29); (4, 30); (3, 31); (2, 32);
   (1, 33); (4, 34); (3, 35); (2, 36); (4, 37); (3, 38); (3, 39); (1, 40);
   (4, 41); (3, 42); (2, 43); (1, 44); (4, 45); (3, 46); (2, 47); (1, 48);
   (4, 49); (3, 50); (1, 51); (4, 52); (3, 53); (2, 54); (1, 55); (4, 56);
   (3, 57); (2, 58); (1, 59); (4, 60); (3, 61); (2, 62); (4, 63); (3, 64);
   (3, 65); (1, 66); (4, 67); (3, 68); (2, 69); (1, 70); (4, 71); (3, 72);
   (2, 73); (4, 74); (3, 75); (3, 76); (1, 77); (4, 78); (3, 79); (2, 80);
   (1, 81); (4, 82); (3, 83); (2, 84); (1, 85); (4, 86); (3, 87); (1, 88);
   (4, 89); (3, 90); (2, 91); (1, 92); (4, 93); (3, 94); (2, 95); (1, 96);
   (4, 97); (3, 98); (2, 99)]

//---

// group students by line id
let studentsByLine = List.groupBy (fun (lineId, _) -> lineId) students

let lineGroups = List.map snd studentsByLine

let rec pairUp2 (lst: (int * int) list) =
    match lst with
    | [] -> []
    | first::(second::tail) -> (first, second) :: pairUp2 tail
    | [x] -> [(x, (-1, -1))]  // Unpaired student gets sentinel pair

let linePairs = List.map pairUp2 lineGroups

let result2 = linePairs
printfn "Result 2: %A" result2
