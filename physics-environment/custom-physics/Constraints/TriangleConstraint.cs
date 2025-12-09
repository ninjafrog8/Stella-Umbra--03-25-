using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class TriangleConstraint : Node
{
	private List<CustomPhysicsBody> _particles = new();

	[Export] public CustomPhysicsBody ChildParticle;
	[Export] public DistanceConstraint ChildConstraint;

	[Export] public Vector2 P1;
	[Export] public Vector2 P2;

	[Export] public float Rotation;


	public override void _Ready()
	{
		//todo merge common logic with constraint (make common parent)
		
		P1 = P1.Rotated(float.RadiansToDegrees(Rotation));
		P2 = P2.Rotated(float.RadiansToDegrees(Rotation));
		
		Vector2[] points = { Vector2.Zero, P1, P2 };

		foreach (Vector2 pos in points)
		{
			CustomPhysicsBody p = (CustomPhysicsBody)ChildParticle.Duplicate();

			p.Position += pos;
			
			_particles.Add(p);
			AddChild(p);
		}

		for (int i = 0; i < 3; i++)
		{
			CustomPhysicsBody b1 = _particles[i];
			CustomPhysicsBody b2 = _particles[(i + 1) % 3];
			
			float particleDistance = b1.Position.DistanceTo(b2.Position);
			
			DistanceConstraint c = (DistanceConstraint)ChildConstraint.Duplicate();
			
			c.Body1 = b1;
			c.Body2 = b2;
			c.On = true;
			c.ConstraintLength = particleDistance;
			
			AddChild(c);
		}
		
		ChildParticle.QueueFree();
		ChildConstraint.QueueFree();
	}
}
