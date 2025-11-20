using Godot;
using System;



public partial class MouseControlledComponent : Node
{
	PhysicsManagerAutoload _physicsManager;

	private IPhysicsObject _parent;
	
	public override void _Ready()
	{
		_physicsManager = PhysicsUtil.GetPhysicsManager(this);
		_physicsManager.PhysicsObjectProcess += ObjectProcess;
		
		_parent = GetParent<IPhysicsObject>();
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
