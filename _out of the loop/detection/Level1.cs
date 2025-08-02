using Godot;
using System;

public partial class Level1 : Node
{
	[Export] public PlayerDetector Checkpoint;
	[Export] public PlayerDetector Slip;
	[Export] public GlobalRecording GlobalRecording;

	public override void _Ready()
	{
		Checkpoint.OnDetect += () =>
		{
			GlobalRecording.Record();
			GD.Print("Checkpoint");
		};
		Slip.OnDetect += () =>
		{
			GlobalRecording.Playback();
			GD.Print("Slip");
		};
	}
}
