using Godot;
using System;

public partial class Ben : Node2D
{
	[Export] public ReversableBody B;

	public bool Direction = true;
	
	public override void _Process(double delta)
	{
		base._Process(delta);


		if (Input.IsActionJustPressed("left_click"))
		{
			B.MouseImpulse();
		}

		if (Input.IsActionJustPressed("right_click"))
		{
			Direction = !Direction;
			B.SetInverse(Direction);
		}
	}
}
