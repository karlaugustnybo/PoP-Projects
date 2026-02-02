/// Banking System Simulation
/// 
/// Demonstrates functional programming concepts:
/// - Type aliases for domain modeling
/// - Tuple-based record structures
/// - Higher-order functions (List.map)
/// - Pure functions with immutable data
/// - Pattern matching for data extraction

// Type aliases for clarity
// CA = Checking Account balance
// SA = Saving Account balance  
// C = Customer: (ID, list of savings accounts, list of checking accounts)
type CA = float
type SA = float
type C =
    int * SA list * CA list

// example customers
let C0 = (0, [100.0; 200.0], [300.0; 400.0])
let C1 = (1, [500.0; 600.0; 700.0], [800.0; 900.0])
let C2 = (2, [1000.0], [1100.0; 1200.0; 1300.0])

let allCustomers = [C0; C1; C2]

// helperfunctions
let SAget ((_, saList, _): C) (saIndex: int) =
    saList.[saIndex]

let CAget ((_, _, caList): C) (caIndex: int) =
    caList.[caIndex]

let rec indexList (lst: 'a list) (index: int) =
    match lst with
    | [] -> []
    | head::tail -> (index, head) :: indexList tail (index + 1)

let updateSA ((id, saList, caList): C) (saIndex: int) (newAmount: float) =
    let newSaList =
        indexList saList 0
        |> List.map (fun (index, amount) -> if index = saIndex then newAmount else amount)
    (id, newSaList, caList)

let updateCA ((id, saList, caList): C) (caIndex: int) (newAmount: float) =
    let newCaList =
        indexList caList 0
        |> List.map (fun (index, amount) -> if index = caIndex then newAmount else amount)
    (id, saList, newCaList)


let transfer ((id, saList, caList): C) (saIndex: int) (caIndex: int) (amount: float) =
    let saAmount = SAget (id, saList, caList) saIndex
    let caAmount = CAget (id, saList, caList) caIndex
    if saAmount >= amount then
        let newSaAmount = saAmount - amount
        let newCaAmount = caAmount + amount
        let updatedCustomer = updateSA (id, saList, caList) saIndex newSaAmount
        let finalCustomer = updateCA updatedCustomer caIndex newCaAmount
        (finalCustomer, "Transfer successful")
    else
        ((id, saList, caList), "Insufficient funds in saving account")

// =============================================================================
// Interest Calculation
// Applies annual interest rate to all saving accounts
// =============================================================================

let interestRate = 0.1

let addInterest ((id, saList, caList): C) =
    let newSaList = List.map (fun amount -> amount + (amount * interestRate)) saList
    (id, newSaList, caList)

let addInterestToAll (allCustomers: C list) =
    List.map addInterest allCustomers

let UpdatedCustomers = addInterestToAll allCustomers


let result1 = transfer (0, [100.0; 200.0], [300.0; 400.0]) 0 0 100
printfn "Result 1: %A" result1

let result2 = transfer (0, [100.0; 200.0], [300.0; 400.0]) 0 0 200
printfn "Result 2: %A" result2

let result3 = addInterestToAll allCustomers
printfn "Result 3: %A" result3
