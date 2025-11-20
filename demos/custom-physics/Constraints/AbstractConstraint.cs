using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public abstract partial class AbstractConstraint : PhysicsObject
{
	
	protected List<CustomPhysicsBody> _particles = new();
	
	[Export] public CustomPhysicsBody ChildParticle;
	[Export] public DistanceConstraint ChildConstraint;

	public override void _Ready()
	{
		base._Ready();
		
		ConstraintInit();
		
		ChildParticle.QueueFree();
		ChildConstraint.QueueFree();
	}

	public abstract void ConstraintInit();


	public void AddParticle(CustomPhysicsBody particle)
	{
		AddChild(particle);
		_particles.Add(particle);
	}
}