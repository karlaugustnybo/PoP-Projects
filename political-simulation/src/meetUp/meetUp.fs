module meetUp

open Canvas
open Color
open simpleGraph

[<AbstractClass>]
type Participant(name: string, politicalview: float, influenciable: float) =

    static let mutable _nextId = 0u
    do _nextId <- _nextId + 1u
    let _id = _nextId

    let mutable _politicalview = politicalview
    let mutable _influenciable = influenciable

    static member getNextId
        with get() = _nextId

    interface System.IComparable with
        member this.CompareTo something =
            match something with
            | :? Participant as other -> this.Id.CompareTo other.Id
            | _ -> -1
    override this.GetHashCode() = this.Id.GetHashCode()
    override this.Equals(something) =
        match something with
        | :? Participant as other -> this.Id.Equals other.Id
        | _ -> false

    member this.Id = _id

    member this.Influenciable 
        with get() = _influenciable
        and set(value) = 
            if value < 0.0 then _influenciable <- 0.0
            elif value > 1.0 then _influenciable <- 1.0
            else _influenciable <- value
    
    member this.PoliticalView 
        with get() = _politicalview
        and set(value) = 
            if value < 0.0 then _politicalview <- 0.0
            elif value > 1.0 then _politicalview <- 1.0
            else _politicalview <- value

    abstract member MatchScore: other: Participant -> float
    default this.MatchScore other = 
        let diff = this.PoliticalView - other.PoliticalView
        1.0 - (System.Math.Abs diff)

    member this.isAMatch other () : bool =
        this.MatchScore other >= 0.5

    abstract member OnInteraction: other:Participant -> isAMatch : bool -> float
    default this.OnInteraction other isAMatch =
        let direction = 
            if isAMatch then
                other.PoliticalView - this.PoliticalView
            else
                this.PoliticalView - other.PoliticalView
        direction * this.Influenciable

type Moderate(name:string, politicalview:float, influenciable:float) =
    inherit Participant(name, politicalview, influenciable)
    override this.OnInteraction other isAMatch =
        let direction = 0.5 - this.PoliticalView
        direction * this.Influenciable


type Extremist(name:string, politicalview:float, influenciable:float) =
    inherit Participant(name, politicalview, influenciable)
    override this.MatchScore other =
        let diff = this.PoliticalView - other.PoliticalView
        let baseScore = 1.0 - (System.Math.Abs diff)
        if baseScore >= 0.9 then baseScore
        else baseScore * 0.5
    override this.OnInteraction other isAMatch =
        if isAMatch then
            let direction = other.PoliticalView - this.PoliticalView
            direction * (this.Influenciable * 0.5)
        else 
            let direction = this.PoliticalView - other.PoliticalView
            direction * this.Influenciable

type Contrarian(name:string, politicalview:float, influenciable:float) =
    inherit Participant(name, politicalview, influenciable)
    override this.MatchScore other =
        let diff = this.PoliticalView - other.PoliticalView
        let baseScore = 1.0 - (System.Math.Abs diff)
        1.0 - baseScore
    override this.OnInteraction other isAMatch =
        let direction = this.PoliticalView - other.PoliticalView
        direction * this.Influenciable

type Normal(name:string, politicalview:float, influenciable:float) =
    inherit Participant(name, politicalview, influenciable)



type participants = Participant list

let participantsToGraph (participants: Participant list) : Graph<uint32> =
    let g = empty<uint32>
    let gWithVertices = 
        participants 
        |> List.fold (fun acc1 p -> addVertex p.Id acc1) g
    let gWithEdges =
        participants
        |> List.fold (fun acc1 p1 ->
            participants
            |> List.fold (fun acc2 p2 ->
                if p1.Id <> p2.Id && p1.isAMatch p2 () then
                    addEdge p1.Id p2.Id acc2
                else
                    acc2
            ) acc1
        ) gWithVertices
    gWithEdges


type Point = float * float
type State = ((Participant * Point) list) * int

let moderate1 = Moderate("Bjørn", 0.3, 0.5)
let moderate2 = Moderate("Freja", 0.7, 0.5)
let moderate3 = Moderate("Søren", 0.5, 0.5) 
let extremist1 = Extremist("Thorvald", 0.1, 0.4)
let extremist2 = Extremist("Sigrid", 0.9, 0.4)
let extremist3 = Extremist("Ragnhild", 0.8, 0.4)   
let contrarian1 = Contrarian("Ødger", 0.2, 0.6)
let contrarian2 = Contrarian("Halfdan", 0.8, 0.6)
let contrarian3 = Contrarian("Thyra", 0.5, 0.6)
let normal1 = Normal("Viggo", 0.4, 0.5)
let normal2 = Normal("Astrid", 0.6, 0.5)
let normal3 = Normal("Ejnar", 0.5, 0.5)

let participantsList = 
    [moderate1 :> Participant;
    moderate2 :> Participant;
    moderate3 :> Participant;
    extremist1 :> Participant;
    extremist2 :> Participant;
    extremist3 :> Participant;
    contrarian1 :> Participant;
    contrarian2 :> Participant;
    contrarian3 :> Participant;
    normal1 :> Participant;
    normal2 :> Participant;
    normal3 :> Participant]


let w, h = 600, 600
let centerX, centerY = 300.0, 300.0
let layoutRadius = 200.0
let rnd = System.Random()
let fontName = "Microsoft Sans Serif"
let font = makeFont fontName 24.0
let smallfont = makeFont fontName 12.0


let combinePictures (pics: PrimitiveTree list) : PrimitiveTree =
    match pics with
    | [] -> filledEllipse black 0.0 0.0 // Empty picture if list is empty
    | list -> List.reduce (fun acc p -> onto p acc) list


let createInitialState (n: int) : State =
    let selectedParticipants = List.take n participantsList
    let angleStep = (2.0 * System.Math.PI) / float n

    
    let parts = selectedParticipants
                |> List.mapi (fun i p ->
                    let angle = float i * angleStep - (System.Math.PI / 2.0)
                    
                    let x = layoutRadius * cos angle
                    let y = layoutRadius * sin angle
                    
                    (p, (x, y))
                )
    (parts, 0)


let updateSimulation (state: State) : State =
    let currentParticipants = fst state 
    let currentTicks = snd state
    let participants = currentParticipants |> List.map fst

    let count = participants.Length
    
    if count >= 2 then
        let idx1 = rnd.Next(count)
        let mutable idx2 = rnd.Next(count)
        while idx1 = idx2 do idx2 <- rnd.Next(count)
        
        let p1 = participants.[idx1]
        let p2 = participants.[idx2]
        
        let isMatch = p1.isAMatch p2 ()
        
        let delta1 = p1.OnInteraction p2 isMatch
        let delta2 = p2.OnInteraction p1 isMatch
        
        p1.PoliticalView <- p1.PoliticalView + delta1
        p2.PoliticalView <- p2.PoliticalView + delta2
    (currentParticipants, currentTicks + 1)



let draw (state: State) : Picture =
    let currentParticipants = fst state 
    
    let edgePics = 
        currentParticipants |> List.collect (fun (p1, (x1, y1)) ->
            currentParticipants |> List.choose (fun (p2, (x2, y2)) ->
                if p1.Id < p2.Id && p1.isAMatch p2 () then
                    let lineShape = piecewiseAffine teal 2.0 [(x1, y1); (x2, y2)]
                    Some (translate centerX centerY lineShape)
                else
                    None
            )
        )

    let nodePics =
        currentParticipants |> List.map (fun (p, (x, y)) ->
            let col = if p.PoliticalView > 0.5 then blue else red
            
            let circle = filledEllipse col 20.0 20.0
            
            let label = text white font (string p.Id)
            
            let typeName = p.GetType().Name
            let typeLabel = text white smallfont typeName
            let typeGraphic = translate 0.0 30.0 typeLabel

            let viewStr = sprintf "%.2f" p.PoliticalView
            let viewLabel = text white smallfont viewStr
            let viewGraphic = translate 0.0 45.0 viewLabel

            let nodeGraphic = onto circle label
            let nodeWithText = onto nodeGraphic (onto typeGraphic viewGraphic)

            translate (centerX + x) (centerY + y) nodeWithText
        )

    let participantList = currentParticipants |> List.map fst
    let views = participantList |> List.map (fun p -> p.PoliticalView)
    
    let mean = 
        if views.IsEmpty then 0.0 
        else List.average views

    let stdDev = 
        if views.IsEmpty then 0.0
        else
            let sumSqDiff = views |> List.sumBy (fun v -> (v - mean) ** 2.0)
            sqrt (sumSqDiff / float views.Length)

    let currentTicks = snd state
    let statsText = 
        sprintf "Time: %d | Mean: %.3f | StdDev: %.3f" currentTicks mean stdDev
    
    let statsPic = 
        text white font statsText
        |> translate (centerX - 294.0) (float h - 30.0)

    let allPics = edgePics @ nodePics @ [statsPic]
    

    let finalTree = combinePictures allPics
    
    make finalTree


let react (state: State) (ev: Event) : State option =
    match ev with
    | Event.TimerTick -> 
        if snd state < 10000 then
            Some (updateSimulation state)
        else
            Some state
    | _ -> None

let initialState = createInitialState 12
let delay = Some 100

let run () = interact "Political Simulation" w h delay draw react initialState
