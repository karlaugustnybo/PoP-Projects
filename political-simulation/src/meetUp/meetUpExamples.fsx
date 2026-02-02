#r "nuget:DIKU.Canvas, 2.0"
#r "nuget: DIKU.Graph, 1.0.0"
#load "meetUp.fs"

open meetUp
open Canvas
open Color
open simpleGraph

let p1 = Moderate("Bjørn", 0.1, 0.4)
let p2 = Extremist("Thorvald", 0.9, 0.2)
let p3 = Contrarian("Ødger", 0.8, 0.3)
let p4 = Normal("Viggo", 0.2, 0.5)


printfn "Participant Moderate ID: %u, Political View: %.2f, Influenciable: %.2f" p1.Id p1.PoliticalView p1.Influenciable
printfn "Participant Extremist ID: %u, Political View: %.2f, Influenciable: %.2f" p2.Id p2.PoliticalView p2.Influenciable
printfn "Participant Contrarian ID: %u, Political View: %.2f, Influenciable: %.2f" p3.Id p3.PoliticalView p3.Influenciable
printfn "Participant Normal ID: %u, Political View: %.2f, Influenciable: %.2f" p4.Id p4.PoliticalView p4.Influenciable
let score1 = p1.MatchScore p2
let score2 = p3.MatchScore p4
printfn "Match Score between Participant 1 and 2: %.2f" score1
printfn "Match Score between Participant 3 and 4: %.2f" score2
let isMatch1 = p1.isAMatch p2 ()
let isMatch2 = p3.isAMatch p4 ()
printfn "Are Participant 1 and 2 a match? %b" isMatch1
printfn "Are Participant 3 and 4 a match? %b" isMatch2
    
let changeInView1 = p1.OnInteraction p2 isMatch1
let changeInView2 = p2.OnInteraction p1 isMatch1
let changeInView3 = p3.OnInteraction p4 isMatch2
let changeInView4 = p4.OnInteraction p3 isMatch2

printfn "Change in Political View after interaction - Participant 1: %.2f" changeInView1
printfn "Change in Political View after interaction - Participant 2: %.2f" changeInView2
printfn "Change in Political View after interaction - Participant 3: %.2f" changeInView3
printfn "Change in Political View after interaction - Participant 4: %.2f" changeInView4

p1.PoliticalView <- p1.PoliticalView + changeInView1
p2.PoliticalView <- p2.PoliticalView + changeInView2
p3.PoliticalView <- p3.PoliticalView + changeInView3
p4.PoliticalView <- p4.PoliticalView + changeInView4
printfn "Updated Political View - Participant 1: %.2f" p1.PoliticalView
printfn "Updated Political View - Participant 2: %.2f" p2.PoliticalView
printfn "Updated Political View - Participant 3: %.2f" p3.PoliticalView
printfn "Updated Political View - Participant 4: %.2f" p4.PoliticalView 

let testValues () =
    let expectedP1 = 0.26
    let expectedP2 = 1.0
    let expectedP3 = 0.98
    let expectedP4 = 0.50
    let tolerance = 0.001

    let closeEnough v1 v2 = abs (v1 - v2) < tolerance

    let p1Correct = closeEnough p1.PoliticalView expectedP1
    let p2Correct = closeEnough p2.PoliticalView expectedP2
    let p3Correct = closeEnough p3.PoliticalView expectedP3
    let p4Correct = closeEnough p4.PoliticalView expectedP4

    let allCorrect = p1Correct && p2Correct && p3Correct && p4Correct
    
    printfn "\n--- Test Results ---"
    printfn "P1 (Expected: %.2f, Actual: %.2f): %b" expectedP1 p1.PoliticalView p1Correct
    printfn "P2 (Expected: %.2f, Actual: %.2f): %b" expectedP2 p2.PoliticalView p2Correct
    printfn "P3 (Expected: %.2f, Actual: %.2f): %b" expectedP3 p3.PoliticalView p3Correct
    printfn "P4 (Expected: %.2f, Actual: %.2f): %b" expectedP4 p4.PoliticalView p4Correct
    printfn "All values match expected: %b" allCorrect
    printfn "--------------------\n"
    
    allCorrect

testValues ()

run ()
