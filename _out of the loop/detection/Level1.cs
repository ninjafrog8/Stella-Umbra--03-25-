using Godot;
using System;

public partial class Level1 : Node
{
	[Export] public PlayerDetector Checkpoint;
	[Export] public PlayerDetector Slip;
	[Export] public PlayerDetector Chainfall;
	[Export] public GlobalRecording GlobalRecording;
	[Export] public Color EnvironmentColor = Color.FromString("#0070e5", Colors.White);
	[Export] public Chain ChainThing;

	public override void _Ready()
	{
		Checkpoint.OnDetect += (Player p) =>
		{
			
		};
		Chainfall.OnDetect += (Player p) =>
		{
			ChainThing.Unfix();
			
			GlobalRecording.Record();
		};
		
		Slip.OnDetect += (Player p) =>
		{
			// disconnect on slip todo color=age so you should be delayed
			p.GetNode<ColorComponent>("ColorComponent").syncGlobal = false;
			
			GlobalRecording.Playback();
		};

		CallDeferred(nameof(Defer));
	}

	public void Defer()
	{
		ColorComponent.ChangeColor(new ColorComponent.ColorChangeArgs(EnvironmentColor, true, 0.0f));
	}
}
