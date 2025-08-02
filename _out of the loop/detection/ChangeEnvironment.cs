using Godot;
using System;

public partial class ChangeEnvironment : PlayerDetector
{
	[Export] public Color ChangeTo = Colors.White;

	public override void SelfOnDetectPlayer()
	{
		ColorComponent.ChangeColor(new ColorComponent.ColorChangeArgs(ChangeTo, true));
	}
}

public partial class PlayerDetector : RayCast2D
{
	bool hasExecuted = false;

	// to be connected to by another node
	public Action OnDetect = null;

	public override void _Process(double delta)
	{
		if (hasExecuted == false && GetCollider() is Player)
		{
			SelfOnDetectPlayer();
			if (OnDetect != null) OnDetect();
			hasExecuted = true; 
		}
	}

	public virtual void SelfOnDetectPlayer() {}
}