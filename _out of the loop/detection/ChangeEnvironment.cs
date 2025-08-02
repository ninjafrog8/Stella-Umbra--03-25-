using Godot;
using System;

public partial class ChangeEnvironment : RayCast2D
{
	bool hasExecuted = false;
	[Export] public Color ChangeTo = Colors.White;

	public override void _Ready()
	{
		
	}

	public override void _Process(double delta)
	{
		if (hasExecuted == false && GetCollider() is Player)
		{
			ColorComponent.ChangeColor(ChangeTo);
		}
	}
}
