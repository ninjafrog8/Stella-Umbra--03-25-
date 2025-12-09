using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class CircleConstraint : AbstractConstraint
{

    [Export] public float Radius = 60;
    [Export] public int PointCount = 16;
    [Export] public float StartDg = 0.0f;

    private float _desiredArea;
    [Export] public float ScalingCoefficient = 0.01f;

    [Export] private Polygon2D _polygon;

    public override void ConstraintInit()
    {

        Vector2 start = Vector2.Up.Rotated(Mathf.DegToRad(StartDg)) * Radius;

        for (int i = 0; i < PointCount; i++)
        {
            var newParticle = (CustomPhysicsBody)ChildParticle.Duplicate();
            newParticle.Position = start;
            start = start.Rotated(2 * Mathf.Pi / PointCount);

            AddParticle(newParticle);
        }

        float particleDistance = _particles[1].GlobalPosition.DistanceTo(_particles[2].GlobalPosition);

        
        Callable addChildToTree = Callable.From((Node constraint) => GetTree().Root.AddChild(constraint));
        for (int i = 0; i < PointCount; i++)
        {
            var b1 = _particles[(i - 1 + PointCount) % PointCount];
            var b2 = _particles[i];

            var constraint = (DistanceConstraint)ChildConstraint.Duplicate();
            constraint.Body1 = b1;
            constraint.Body2 = b2;
            constraint.On = true;
            constraint.ConstraintLength = particleDistance;


            addChildToTree.CallDeferred(constraint);
            
            // GetTree().Root.CallDeferred("add_child", constraint);
        }

        var points = GetPoints();
        _desiredArea = PhysicsUtil.AreaOfPolygon(points);

        // Vector2 largestPoint = ; idk what this is for but its not being used
        
        _polygon.UV = points.ToArray();
    }

    public override void _Process(double delta)
    {
        _polygon.Polygon = GetPoints().ToArray();
    }

    public override void ConstraintProcess(float delta)
    {
        Dilation((float)delta);
    }



    private void Dilation(float delta)
    {
        var points = GetPoints();
        float currentArea = PhysicsUtil.AreaOfPolygon(points);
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

        Vector2 fromTo = UtilV.FromToV(before, next);
        Vector2 normal = fromTo.Normalized();
        Vector2 perp = normal.Rotated(Mathf.DegToRad(-90));
        
        // _particles[index].ConstraintAdjustments.Add(perp * scaleMultiplicand);
        _particles[index].ApplyImpulse(perp * scaleMultiplicand);
    }

    private int WrapParticleIndex(int index)
    {
        return index % _particles.Count;
    }

    public override void ApplyForce(Vector2 force)
    {
        foreach (var p in _particles)
        {
            p.ApplyForce(force);
        }
    }
    
    public override void ApplyImpulse(Vector2 impulse)
    {
        foreach (var p in _particles)
        {
            p.ApplyImpulse(impulse);
        }
    }

    private List<Vector2> GetPoints()
    {
        return PhysicsUtil.NodePositions(_particles);
    }

    public override Vector2 Center
    {
        get
        {
            List<Vector2> original = GetPoints();

            return UtilV.AverageV(original);
        }
    }
}