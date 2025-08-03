using Godot;
using System;
public partial class PlayerDetector : RayCast2D
{
	bool hasExecuted = false;
	[Export] public bool Enabled = true;

	// to be connected to by another node
	public Action<Player> OnDetect = null;

	public override void _Process(double delta)
	{
		if (!Enabled) return;
		
		if (hasExecuted == false && GetCollider() is Player col)
		{
			SelfOnDetectPlayer(col);
			if (OnDetect != null) OnDetect(col);
			hasExecuted = true; 
		}
	}

	public virtual void SelfOnDetectPlayer(Player col) {}
}