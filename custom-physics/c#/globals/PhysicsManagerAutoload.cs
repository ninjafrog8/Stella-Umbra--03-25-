using Godot;
using System;

public partial class PhysicsManagerAutoload : Node
{
	
	[Signal] public delegate void PhysicsObjectProcessEventHandler(float delta);
		
	[Signal] public delegate void PhysicsConstraintProcessEventHandler(float delta);

	[Signal] public delegate void EnforceConstraintProcessEventHandler(float delta);

	public static PhysicsManagerAutoload Instance;

	public override void _Ready()
	{
		Instance = this;
	}


	public override void _PhysicsProcess(double deltaTime_)
	{
		float deltaTime = (float)deltaTime_;
		
		for (int i = 0; i < 10; i++)
		{
			EmitSignalPhysicsConstraintProcess(deltaTime);
			EmitSignalEnforceConstraintProcess(deltaTime);
			
		}
		EmitSignalPhysicsObjectProcess(deltaTime);
	}
}

