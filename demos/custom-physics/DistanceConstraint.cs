using Godot;
using System;
using System.Linq;

[GlobalClass]
public partial class DistanceConstraint : Node2D
{
    [Export]
    public float ConstraintLength { get; set; } = 100.0f;

    [Export]
    public bool On { get; set; } = true;

    [Export]
    public CustomPhysicsBody Body1 { get; set; }

    [Export]
    public CustomPhysicsBody Body2 { get; set; }

    private Line2D _line;
    private CustomPhysicsBody[] _childrenBodies;
    private PhysicsManagerAutoload _physicsManager;

    public override void _Ready()
    {
        // Initialize the Line2D node if it exists
        _line = GetNodeOrNull<Line2D>("Line2D");

        // Get the singleton instance of the PhysicsManager
        _physicsManager = GetNode<PhysicsManagerAutoload>("/root/PhysicsManagerAutoload");

        if (On)
        {
            // Ensure both bodies are assigned in the editor
            if (Body1 == null || Body2 == null)
            {
                GD.PrintErr("DistanceConstraint is missing one or both of its physics bodies.");
                return;
            }

            _childrenBodies = new[] { Body1, Body2 };
            // Connect to the physics manager's signal
            _physicsManager.PhysicsConstraintProcess += ProcessConstraint;
        }
    }

    public override void _ExitTree()
    {
        _physicsManager.PhysicsConstraintProcess -= ProcessConstraint;
    }

    public void ProcessConstraint(float delta)
    {
        if (!On || _childrenBodies == null)
        {
            return;
        }

        Vector2 p1 = _childrenBodies[0].GlobalPosition;
        Vector2 p2 = _childrenBodies[1].GlobalPosition;

        // Calculate the midpoint and the direction between the two bodies
        Vector2 midpoint = (p1 + p2) * 0.5f;
        Vector2 dir = p1.DirectionTo(p2);

        // Calculate the target offset from the midpoint
        Vector2 midpointToTarget = dir * ConstraintLength * 0.5f;

        // Determine the target positions for each body
        var targets = new[]
        {
            midpoint - midpointToTarget, // Target for body1
            midpoint + midpointToTarget  // Target for body2
        };

        // Apply impulses to move each body towards its target position
        for (int i = 0; i < 2; i++)
        {
            CustomPhysicsBody body = _childrenBodies[i];
            Vector2 relativeAdjustment = targets[i] - body.GlobalPosition;
            body.ApplyImpulse(relativeAdjustment);
        }
    }

    // _Process is used for visual updates, like drawing the line
    public override void _Process(double delta)
    {
        // Update the line's points every frame to connect the bodies
        if (_line != null && _childrenBodies != null && _childrenBodies.All(b => IsInstanceValid(b)))
        {
            _line.Points = _childrenBodies.Select(b => b.GlobalPosition - _line.GlobalPosition).ToArray();
        }
    }
}