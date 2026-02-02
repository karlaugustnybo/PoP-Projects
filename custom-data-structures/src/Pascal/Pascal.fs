/// Pascal's Triangle Calculator
/// 
/// Computes binomial coefficients using both recursive and iterative approaches.
/// 
/// Demonstrates:
/// - Recursive mathematical computation
/// - Dynamic programming with memoization (array-based)
/// - Option types for error handling
/// - Pattern matching with guards

module Pascal

let rec pascal ((n: int), (k: int)) : int option =
  match (n, k) with
  | (_, 0) when n > 0 -> Some 1
  | (_, _) when n = k -> Some 1
  | (_, _) when n > k && k > 0 -> (
      match (pascal (n - 1, k - 1), pascal (n - 1, k)) with
      | (Some a, Some b) -> Some (a + b)
      | _ -> None)
  | _ -> None

let pascalNoRec (n: int, k: int) : int option=
    if n < 0 || k < 0 || k > n then
        None
    else

        let pascalMatrix = Array.init (n + 1) (fun i -> Array.zeroCreate (i + 1))
        pascalMatrix.[0].[0] <- 1
        for i in 1 .. n do
            pascalMatrix.[i].[0] <- 1
            pascalMatrix.[i].[i] <- 1
            for j in 1 .. i - 1 do
                pascalMatrix.[i].[j] <-
                    pascalMatrix.[i - 1].[j - 1] + pascalMatrix.[i - 1].[j]
        Some pascalMatrix.[n].[k]
