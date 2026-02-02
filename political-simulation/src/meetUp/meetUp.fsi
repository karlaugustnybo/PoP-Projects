/// <summary>
/// A module for simulating social interactions between participants with varying political views.
/// </summary>
module meetUp

open Canvas
open Color
open simpleGraph

/// <summary>
/// Represents an abstract base class for a meeting participant.
/// </summary>
/// <remarks>
/// This class handles unique ID generation and stores core properties like political alignment and susceptibility to influence.
/// </remarks>
[<AbstractClass>]
type Participant =
    /// <summary>
    /// Initializes a new instance of the Participant class.
    /// </summary>
    /// <param name="name">The display name of the participant.</param>
    /// <param name="politicalview">A value representing the political stance (e.g., -1.0 to 1.0).</param>
    /// <param name="influenciable">A coefficient (0.0 to 1.0) indicating how easily the participant changes their view.</param>
    new: name: string * politicalview: float * influenciable: float -> Participant

    /// <summary>
    /// Gets the next available unique identifier for a participant.
    /// </summary>
    static member getNextId: uint32

    /// <summary>
    /// Gets the unique identifier for this participant.
    /// </summary>
    member Id: uint32

    /// <summary>
    /// Gets or sets the susceptibility of the participant to change their views.
    /// </summary>
    member Influenciable: float with get, set

    /// <summary>
    /// Gets or sets the current political view of the participant.
    /// </summary>
    member PoliticalView: float with get, set

    /// <summary>
    /// Calculates a compatibility score with another participant.
    /// </summary>
    /// <param name="other">The other participant to compare against.</param>
    /// <returns>A float value representing the match score.</returns>
    abstract member MatchScore: other: Participant -> float

    /// <summary>
    /// Determines if another participant is considered a match based on internal logic.
    /// </summary>
    /// <param name="other">The participant to evaluate.</param>
    /// <returns>True if they are a match; otherwise, false.</returns>
    member isAMatch: other: Participant -> unit -> bool

    /// <summary>
    /// Defines the behavior when interacting with another participant.
    /// </summary>
    /// <param name="other">The participant being interacted with.</param>
    /// <param name="isAMatch">Whether the two participants are considered a match.</param>
    /// <returns>The resulting change or impact value of the interaction.</returns>
    abstract member OnInteraction: other: Participant -> isAMatch: bool -> float

    /// <summary>
    /// Compares this participant to another object.
    /// </summary>
    interface System.IComparable

/// <summary>
/// Represents a participant with moderate views who seeks the middle of the political spectrum.
/// </summary>
type Moderate =
    inherit Participant
    new: name: string * politicalview: float * influenciable: float -> Moderate

/// <summary>
/// Represents a participant that almost only gets influenced by people with similar views.
/// </summary>
type Extremist =
    inherit Participant
    new: name: string * politicalview: float * influenciable: float -> Extremist

/// <summary>
/// Represents a participant who matches with people of opposing views and always moves away from everybody.
/// </summary>
type Contrarian =
    inherit Participant
    new: name: string * politicalview: float * influenciable: float -> Contrarian

/// <summary>
/// Represents a standard participant that moves towards people they are similar to.
/// </summary>
type Normal =
    inherit Participant
    new: name: string * politicalview: float * influenciable: float -> Normal

/// <summary>
/// A type alias for a list of participants.
/// </summary>
type participants = Participant list

/// <summary>
/// Converts a list of participants into a graph structure where edges represent connections or interactions.
/// </summary>
/// <param name="participants">The list of participants to convert.</param>
/// <returns>A generic Graph where nodes are participant IDs.</returns>
val participantsToGraph: participants: Participant list -> Graph<uint32>


/// <summary>
/// A type alias representing a point in 2D space.
/// </summary>
type Point = float * float

/// <summary>
/// Represents the state of the simulation as a list of participants and their positions.
/// </summary>
type State = ((Participant * Point) list) * int

/// <summary>
/// Runs the political simulation with a graphical interface.
/// </summary>
val run : unit -> unit