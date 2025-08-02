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