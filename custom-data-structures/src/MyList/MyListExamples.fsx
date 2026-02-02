module MyListExamples

open MyList

let exampleList1 = Something (1, Something (2, Something (3, Empty)))
let exampleList2 = Something ("a", Something ("b", Something ("c", Empty)))
let exampleList3: int MyList = Empty

let takenList1 = take 2 exampleList1
let takenList2 = take 2 exampleList2
let takenList3 = take 2 exampleList3

let droppedList1 = drop 2 exampleList1
let droppedList2 = drop 2 exampleList2
let droppedList3 = drop 2 exampleList3

let lengthOfList1 = length exampleList1
let lengthOfList2 = length exampleList2
let lengthOfList3 = length exampleList3

let mappedList1 = map (fun x -> x * 2) exampleList1
let mappedList2 = map (fun x -> x + "!") exampleList2
let mappedList3 = map (fun x -> x) exampleList3

let runExamples () =
    ( takenList1, takenList2, takenList3,
      droppedList1, droppedList2, droppedList3,
      lengthOfList1, lengthOfList2, lengthOfList3,
      mappedList1, mappedList2, mappedList3 )

let exampleResults = 
    printfn "%A" (runExamples ())

exampleResults
