using Godot;
using System;

public struct InteractableInfo
{
    public Vector2 Position;
    public Action<Player> OnInteract;
}

/// <summary>
/// A merged autoload script that handles global signals and player input state.
/// To use this, add it as an Autoload (Singleton) in your Godot Project Settings.
/// </summary>
/// 
public partial class PlayerAutoload : Node
{
    // --- Global Signals ---

    /// <summary>
    /// Emitted when an interaction occurs.
    /// </summary>
    /// <param name="position">The global position of the interaction.</param>
    /// <param name="emitter">The object that initiated the interaction.</param>
    //[Signal] public delegate void InteractionEventHandler(Vector2 position, Callable onInteract);
    static public event EventHandler<InteractableInfo> Interaction;
    
    static public void EmitInteraction(Vector2 position, Action<Player> onInteract) => Interaction?.Invoke(null, new InteractableInfo { Position = position, OnInteract = onInteract });

    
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