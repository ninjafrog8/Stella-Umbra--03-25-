using Godot;
using System;


public interface MyPhysicsObject
{
	void ApplyForce(Vector2 force);
	void ApplyImpulse(Vector2 impulse);

	/// <summary>
	/// Return the center of the phyiscs object
	/// </summary>
	/// <returns></returns>
	Vector2 Center { get; }
}

public partial class MouseControlledComponent : Node
{
	PhysicsManagerAutoload PhysicsManager;

	private MyPhysicsObject _parent;
	
	public override void _Ready()
	{
		PhysicsManager = PhysicsUtil.GetPhysicsManager(this);
		PhysicsManager.PhysicsObjectProcess += ObjectProcess;
		
		_parent = GetParent<MyPhysicsObject>();
	}

	private void ObjectProcess(float _delta)
	{
		Vector2 target = ((Node2D)_parent).GetGlobalMousePosition();
		
		Vector2 avgPos = _parent.Center;
		
		Vector2 dir = avgPos.DirectionTo(target);
        
		if (Input.IsMouseButtonPressed(MouseButton.Left))
		{

			_parent.ApplyForce(dir * 2000);
		}
        
		if (Input.IsActionJustPressed("jump")) 
		{
			_parent.ApplyImpulse(dir * 50);
		}
	}
}
