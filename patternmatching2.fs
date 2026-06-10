let printSeason month=
 match month with
 |"December"|"January"|"February"->printfn "Winter"
 |"March"|"April"->printfn "Spring"
 |"May"|"June"->printfn "Summer"
 |"July"|"August"->printfn "Rainy"
 |"September"|"October"|"November"->printfn "Autumn"
printSeason "February"