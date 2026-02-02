module PascalTests

open Pascal

let hasPropertyOne (n, k) : bool =
    if k < 0 || n < 0 || k > n then
        false  // Invalid inputs
    elif k = 0 || n = k then
        try
            pascal (n, k) = Some 1
        with
        | _ -> false
    else
        false


let hasPropertyOneNoRec (n, k) =
    if k < 0 || n < 0 || k > n then
        false  // Invalid inputs
    elif k = 0 || n = k then
        try
            pascalNoRec (n, k) = Some 1
        with
        | _ -> false
    else
        false


let hasPropertyTwo (n, k) =
    if n <= 0 || k <= 0 || k >= n then
        false
    else
        try
            match pascal (n, k), pascal (n - 1, k - 1), pascal (n - 1, k) with
            | Some result, Some left, Some right ->
                result = left + right
            | _ ->
                false 
        with
        | _ -> false


let hasPropertyTwoNoRec (n, k) =
    if n <= 0 || k <= 0 || k >= n then
        false
    else
        try
            match pascalNoRec (n, k), pascalNoRec (n - 1, k - 1), pascalNoRec (n - 1, k) with
            | Some result, Some left, Some right ->
                result = left + right
            | _ ->
                false
        with
        | _ -> false



let testInputs = [
    // Base cases (Property 1)
    (0, 0);   // Smallest valid input
    (1, 0);   // k = 0
    (1, 1);   // k = n


    // Recursive cases (Property 2)
    (2, 1);   // Smallest recursive case
    (3, 2);   // n > k > 0
  
    
    // Invalid cases
    (-1, 0);  // Negative n
    (0, -1);  // Negative k
    (3, 4);   // k > n
    (-2, -1); // Both negative
    
    // Large values
    (30, 15);

    //min and max int values (causes overflow errors)
    (*
    (System.Int32.MaxValue, 3); 
    (System.Int32.MaxValue, System.Int32.MaxValue);
    (System.Int32.MinValue, 3);
    (System.Int32.MinValue, System.Int32.MinValue);
    (System.Int32.MaxValue + 1, 3)
    (System.Int32.MinValue - 1, 3)
*)
]

let runTests () =
    testInputs |> List.map (fun input -> 
        (input, hasPropertyOne input, hasPropertyOneNoRec input,
         hasPropertyTwo input, hasPropertyTwoNoRec input)
    )

  


let testResults = 
    let testResults = runTests()
    printfn "Form: input, hasPropertyOne, hasPropertyOneNoRec, hasPropertyTwo, hasPropertyTwoNoRec."
    printfn "Test results:"
    printfn  "%A" testResults

testResults

