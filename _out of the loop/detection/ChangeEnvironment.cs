using Godot;
using System;

public partial class ChangeEnvironment : PlayerDetector
{
	[Export] public Color ChangeTo = Colors.White;

	public override void SelfOnDetectPlayer(Player _)
	{
		ColorComponent.ChangeColor(new ColorComponent.ColorChangeArgs(ChangeTo, true));
	}
}

public partial class PlayerDetector : RayCast2D
{
	bool hasExecuted = false;

	// to be connected to by another node
	public Action<Player> OnDetect = null;

	public override void _Process(double delta)
	{
		if (hasExecuted == false && GetCollider() is Player col)
		{
			SelfOnDetectPlayer(col);
			if (OnDetect != null) OnDetect(col);
			hasExecuted = true; 
		}
	}

	public virtual void SelfOnDetectPlayer(Player col) {}
}