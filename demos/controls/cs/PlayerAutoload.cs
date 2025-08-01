using Godot;
using System;

/// <summary>
/// A merged autoload script that handles global signals and player input state.
/// To use this, add it as an Autoload (Singleton) in your Godot Project Settings.
/// </summary>
public partial class PlayerAutoload : Node
{
    // --- Global Signals ---

    /// <summary>
    /// Emitted when an interaction occurs.
    /// </summary>
    /// <param name="position">The global position of the interaction.</param>
    /// <param name="emitter">The object that initiated the interaction.</param>
    [Signal]
    public delegate void InteractionEventHandler(Vector2 position, Callable onInteract);

    /// <summary>
    /// Emitted to report an entity's location.
    /// Note: The original 'Entity' type from GDScript has been replaced with 'Node'.
    /// You can change this to a more specific custom class if you have one (e.g., public partial class Entity : Node).
    /// </summary>
    /// <param name="position">The global position of the entity.</param>
    /// <param name="entity">The entity node itself.</param>
    [Signal]
    public delegate void EntityLocationEventHandler(Vector2 position, Node entity);


    // --- Player Input State ---

    /// <summary>
    /// Stores the last calculated input direction.
    /// </summary>
    public Vector2 InputDirection { get; private set; } = Vector2.Zero;

    /// <summary>
    /// Calculates the current input direction vector based on pressed "ui_..." actions.
    /// This is a direct C# conversion of the logic from your GDScript.
    /// </summary>
    /// <returns>A Vector2 representing the current input direction.</returns>
    public Vector2 ProcessInputDirection()
    {
        var direction = Vector2.Zero;
        
        if (Input.IsActionPressed("right"))
            direction.X += 1;
        if (Input.IsActionPressed("left"))
            direction.X -= 1;
        if (Input.IsActionPressed("down"))
            direction.Y += 1;
        if (Input.IsActionPressed("up"))
            direction.Y -= 1;
        
        // Update the property to store the latest value
        InputDirection = direction;
        return InputDirection;
    }
}