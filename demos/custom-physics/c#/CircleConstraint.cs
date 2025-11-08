using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class CircleConstraint : Node2D
{
    private List<CustomPhysicsBody> _particles = new();

    [Export] public CustomPhysicsBody ChildParticle;
    [Export] public DistanceConstraint ChildConstraint;
    [Export] public float Radius = 60;
    [Export] public int PointCount = 16;
    [Export] public float StartDg = 0.0f;

    private float _desiredArea;
    [Export] public float ScalingCoefficient = 0.01f;

    private Polygon2D _polygon;
    
    
    public PhysicsManagerAutoload PhysicsManager;

    public override void _Ready()
    {
        _polygon = GetParent().GetNode<Polygon2D>("Polygon2D");
        
        PhysicsManager = GetNodeOrNull<PhysicsManagerAutoload>("/root/PhysicsManagerAutoload");
        if (PhysicsManager == null)
            GD.PushError("PhysicsManagerAutoload not found.");
        
        Vector2 start = Vector2.Up.Rotated(Mathf.DegToRad(StartDg)) * Radius;

        for (int i = 0; i < PointCount; i++)
        {
            var newParticle = (CustomPhysicsBody)ChildParticle.Duplicate();
            newParticle.Position = start;
            start = start.Rotated(2 * Mathf.Pi / PointCount);

            AddChild(newParticle);
            _particles.Add(newParticle);
        }

        float particleDistance = _particles[1].GlobalPosition.DistanceTo(_particles[2].GlobalPosition);

        for (int i = 0; i < PointCount; i++)
        {
            var b1 = _particles[(i - 1 + PointCount) % PointCount];
            var b2 = _particles[i];

            var constraint = (DistanceConstraint)ChildConstraint.Duplicate();
            constraint.Body1 = b1;
            constraint.Body2 = b2;
            constraint.On = true;
            constraint.ConstraintLength = particleDistance;

            GetTree().Root.CallDeferred("add_child", constraint);
        }

        ChildParticle.QueueFree();
        ChildConstraint.QueueFree();

        var points = GetPoints();
        _desiredArea = SolverMath.AreaOfPolygon2(points);

        PhysicsManager.PhysicsConstraintProcess += ConstraintProcess;
        PhysicsManager.PhysicsObjectProcess += ObjectProcess;

        // Vector2 largestPoint = ; idk what this is for but its not being used
        
        
        _polygon.UV = points.ToArray();
    }

    public override void _Process(double delta)
    {
        _polygon.Polygon = GetPoints();
    }

    private void ConstraintProcess(float delta)
    {
        Dilation((float)delta);
    }

    private void ObjectProcess(float _delta)
    {
        if (Input.IsMouseButtonPressed(MouseButton.Left))
        {
            Vector2 target = GetGlobalMousePosition();
            Vector2 avgPos = GetCenter();
            Vector2 dir = avgPos.DirectionTo(target);

            ApplyForce(dir * 2000);
        }
    }

    private void Dilation(float delta)
    {
        var points = GetPoints();
        float currentArea = SolverMath.AreaOfPolygon2(points);
        float scaleMultiplicand = ScalingCoefficient * (_desiredArea - currentArea);

        for (int i = 0; i < _particles.Count; i++)
        {
            ScaleParticle(i, scaleMultiplicand, delta);
        }
    }

    private void ScaleParticle(int index, float scaleMultiplicand, float _delta)
    {
        Vector2 next = _particles[WrapParticleIndex(index + 1)].GlobalPosition;
        Vector2 before = _particles[(index - 1 + _particles.Count) % _particles.Count].GlobalPosition;

        Vector2 fromTo = CustomPhysicsBody.SolverMathDEPRICATED.FromToV(before, next);
        Vector2 normal = fromTo.Normalized();
        Vector2 perp = normal.Rotated(Mathf.DegToRad(-90));
        
        // _particles[index].ConstraintAdjustments.Add(perp * scaleMultiplicand);
        _particles[index].ApplyImpulse(perp * scaleMultiplicand);
    }

    private int WrapParticleIndex(int index)
    {
        return index % _particles.Count;
    }

    private void ApplyForce(Vector2 force)
    {
        foreach (var p in _particles)
        {
            p.ApplyForce(force);
        }
    }

    private Vector2[] GetPoints()
    {
        return SolverMath.NodePositions(_particles);
    }

    private Vector2 GetCenter()
    {
        Vector2[] original = GetPoints();
        Vector2?[] nullableArray = original.Select(v => (Vector2?)v).ToArray();
        
        return CustomPhysicsBody.SolverMathDEPRICATED.AverageV(nullableArray);
    }

    static class SolverMath //todo probably should be merged with CustomPhysicsBody.SolverMath (like the original file)
    {
        public static Vector2[] NodePositions(List<CustomPhysicsBody> nodes)
        {
            return nodes.ConvertAll(x => x.GlobalPosition).ToArray();
        }

        public static float AreaOfPolygon2(Vector2[] points)
        {
            float area = 0.0f;
            int count = points.Length;
            for (int i = 0; i < count; i++)
            {
                Vector2 p1 = points[i];
                Vector2 p2 = points[(i + 1) % count];
                area += (p1.X * p2.Y) - (p2.X * p1.Y);
            }

            return Math.Abs(area) * 0.5f;
        }
        
    }
}