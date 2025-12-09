using Godot;
using System;


public interface IPhysicsObject
{
	void ApplyForce(Vector2 force);
	void ApplyImpulse(Vector2 impulse);

	/// <summary>
	/// Return the center of the phyiscs object
	/// </summary>
	/// <returns></returns>
	Vector2 Center { get; }


	void ObjectProcess(float delta);
	void ConstraintProcess(float delta);
	void ApplyConstraintProcess(float delta);
	
	PhysicsManagerAutoload PhysicsManager { get; set;  }
}


//todo choose what features to be part of interface (bodies that may need to have protocols for eg collisions) and features for base class (signals, being part of my physics process, etc)
public abstract partial class PhysicsObject : CharacterBody2D, IPhysicsObject
{
	public abstract Vector2 Center { get; }

	public PhysicsManagerAutoload PhysicsManager { get; set; }

	public override void _Ready() => PhysicsObjecInit();
	public override void _ExitTree() => PhysicsObjectExit();

	void PhysicsObjecInit() //todo move into abstract class
	{
		PhysicsManager = PhysicsManagerAutoload.Instance;
			
		PhysicsManager.PhysicsConstraintProcess += ConstraintProcess;
		PhysicsManager.EnforceConstraintProcess += ApplyConstraintProcess;
		PhysicsManager.PhysicsObjectProcess += ObjectProcess;
	}

	void PhysicsObjectExit()
	{
		PhysicsManager.PhysicsConstraintProcess -= ConstraintProcess;
		PhysicsManager.EnforceConstraintProcess -= ApplyConstraintProcess;
		PhysicsManager.PhysicsObjectProcess -= ObjectProcess;
	}
	
	public virtual void ObjectProcess(float delta) {}
	public virtual void ConstraintProcess(float delta) {}
	public virtual void ApplyConstraintProcess(float delta) {}
	
	public abstract void ApplyForce(Vector2 force);
	public abstract void ApplyImpulse(Vector2 impulse);
	
}

