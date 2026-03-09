module Tasks

// Функция для получения максимальной цифры числа
let getMaxDigits (numbers: int list) : int list =
    let getMaxDigit (number: int) : int =
        number.ToString()
        |> Seq.map (fun c -> int c - int '0')
        |> Seq.max
    
    numbers
    |> List.map getMaxDigit

// Функция для подсчета суммарной длины строк
let getTotalStringsLength (strings: string list) : int =
    strings
    |> List.sumBy (fun s -> s.Length)

// Функция для ввода списка чисел с клавиатуры
let inputNumbers () =
    printf "Введите натуральные числа через пробел: "
    let input = System.Console.ReadLine()
    input.Split(' ')
    |> Array.filter (fun s -> s <> "")
    |> Array.map int
    |> Array.toList

// Функция для ввода списка строк с клавиатуры
let inputStrings () =
    printf "Введите строки через пробел: "
    let input = System.Console.ReadLine()
    input.Split(' ')
    |> Array.filter (fun s -> s <> "")
    |> Array.toList

[<EntryPoint>]
let main argv =
    // Задание 1
    printfn "ЗАДАНИЕ 1: Получение максимальных цифр чисел"
    let numbers = inputNumbers()
    let maxDigits = getMaxDigits numbers
    printfn "Исходный список чисел: %A" numbers
    printfn "Максимальные цифры: %A" maxDigits
    printfn ""
    
    // Задание 2
    printfn "ЗАДАНИЕ 2: Подсчет суммарной длины строк"
    let strings = inputStrings()
    let totalLength = getTotalStringsLength strings
    printfn "Исходный список строк: %A" strings
    printfn "Суммарная длина: %d" totalLength
    
    0