using Godot;
using System;

public partial class NextLevel : PlayerDetector
{
	[Export] public PackedScene NextLevelScene;

	public override void SelfOnDetectPlayer(Player _)
	{
		if (NextLevelScene != null)
		{
			GetTree().ChangeSceneToPacked(NextLevelScene);
		}
		else
		{
			GD.PrintErr("NextLevelScene is not assigned!");
		}

	}
}