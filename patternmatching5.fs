let compareInt x=
 match x with
 |(var1,var2)when var1>var2->printfn "%d is greater than %d" var1  var2
 |(var1,var2)when var1<var2->printfn "%d is less than %d" var1 var2
 |(var1,var2)->printfn "%d equals %d" var1 var2
compareInt(11,25)