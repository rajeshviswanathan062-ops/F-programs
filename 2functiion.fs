let applyFunction(f:int->int->int)x y=f x y
let mul x y=x*y
let res=applyFunction mul 5 7
printfn "%d" res