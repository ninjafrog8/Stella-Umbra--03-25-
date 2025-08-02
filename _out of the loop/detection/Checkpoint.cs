using Godot;
using System;

public partial class Checkpoint : RayCast2D
{
	bool hasExecuted = false;

	public override void _Ready()
	{
		
	}

	public override void _Process(double delta)
	{
		if (hasExecuted == false && GetCollider() is Player)
		{
			
		}
	}
}