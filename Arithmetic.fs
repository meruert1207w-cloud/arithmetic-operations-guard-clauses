module Arithmetic

/// Convert an input to a non-negative finite number. Null also covers missing/undefined values.
let private validate (value: obj) : Result<float, string> =
    if isNull value then
        Error "Input cannot be null or undefined."
    else
        let parsed =
            match value with
            | :? byte as n -> Some(float n)
            | :? sbyte as n -> Some(float n)
            | :? int16 as n -> Some(float n)
            | :? uint16 as n -> Some(float n)
            | :? int as n -> Some(float n)
            | :? uint32 as n -> Some(float n)
            | :? int64 as n -> Some(float n)
            | :? uint64 as n -> Some(float n)
            | :? single as n -> Some(float n)
            | :? double as n -> Some n
            | :? decimal as n -> Some(float n)
            | _ -> None

        match parsed with
        | None -> Error "Input must be a numeric value."
        | Some n when System.Double.IsNaN n || System.Double.IsInfinity n ->
            Error "Input must be a finite number."
        | Some n when n < 0.0 -> Error "Negative values are not allowed."
        | Some n -> Ok n

let private calculate operation left right =
    match validate left, validate right with
    | Error message, _ -> Error message
    | _, Error message -> Error message
    | Ok a, Ok b -> Ok (operation a b)

/// Add two non-negative numeric inputs.
let add =
    fun (left: obj) (right: obj) ->
        calculate (+) left right

/// Subtract two non-negative numeric inputs; the result may be negative.
let subtract =
    fun (left: obj) (right: obj) ->
        calculate (-) left right

/// Multiply two non-negative numeric inputs.
let multiply =
    fun (left: obj) (right: obj) ->
        calculate (*) left right

/// Divide two non-negative numeric inputs, guarding against division by zero.
let divide =
    fun (left: obj) (right: obj) ->
        match validate left, validate right with
        | Error message, _ -> Error message
        | _, Error message -> Error message
        | Ok _, Ok 0.0 -> Error "Division by zero is not allowed."
        | Ok a, Ok b -> Ok (a / b)
