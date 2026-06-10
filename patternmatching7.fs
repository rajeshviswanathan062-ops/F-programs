type Point={x:float;y:float}
let evaluatePoint(point:Point)=
 match point with
 |{x=0.0;y=0.0}->printfn "Point is at the origin."
 |{x=xVal;y=0.0}->printfn "Point is on the x-axis. Value is %f." xVal
 |{x=0.0;y=yval}->printfn "Point is on the y-axis. Value is %f." yval
 |{x=xVal;y=yVal}->printfn "Point is at (%f,%f)." xVal yVal
evaluatePoint{x=0.0;y=0.0}