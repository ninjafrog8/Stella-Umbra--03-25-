using Godot;
using System;
using System.Threading;
using System.Threading.Tasks;


public partial class Intro : BaseLevel
{
	/*
	[Export] public Color EnvironmentColor = Color.FromString("#0070e5", Colors.White);
	
	[Export] public PlayerDetector EndAnim;
	
	[Export] public GlobalRecording GlobalRecording;
	*/
	
	[Export] public PlayerDetector StartRecording;
	
	[Export] public PlayerDetector TimeSlip;
	[Export] public PlayerDetector Chainfall;
	[Export] public ChangeEnvironment ChangeEnvironment;
	[Export] public PlayerDetector Unpause;
	
	[Export] public Chain ChainThing;

	public override void _Ready()
	{
		StartRecording.OnDetect += (Player p) =>
		{
			GlobalRecording.Record();
		};

		ChangeEnvironment.OnDetect += (Player p) =>
		{
		};
		
		
		Chainfall.OnDetect += (Player p) =>
		{
			ChainThing.Unfix();
			
		};
		
		TimeSlip.OnDetect += (Player p) =>
		{
			// disconnect on slip todo color=age so you should be delayed
			p.GetNode<ColorComponent>("ColorComponent").syncGlobal = false;
			
			//GlobalRecording.Playback();
			
			GlobalRecording.PerRecording((r) => r.PlayOnce());
			GlobalRecording.PerRecording((r) => r.OnPlayProcess(GetProcessDeltaTime()));;
			
			GlobalRecording.PerRecording((r) => r.TogglePause());

			Unpause.Enabled = true;

		};

		Unpause.Enabled = false;
		Unpause.OnDetect += (Player p) =>
		{
			GlobalRecording.PerRecording((r) => r.TogglePause());
		};

		EndAnim.OnDetect += (Player p) =>
		{
			TweenStuff.TweenOverride(
				Player.RealPlayer,
				null,
				Player.RealPlayer,
				"global_position",
				Player.RealPlayer.GlobalPosition + (Vector2.Up * 70),
				1.5d,
				Tween.TransitionType.Sine,
				Tween.EaseType.Out
			);

			TweenStuff.TweenOverride(
				Player.RealPlayer,
				null,
				Player.RealPlayer,
				"modulate",
				Player.RealPlayer.Modulate * Colors.Transparent,
				1.5d,
				Tween.TransitionType.Sine,
				Tween.EaseType.Out
			);

			ChainThing.HasPlayer = false;
			ChainThing.Unfix();
		};

		CallDeferred(nameof(Defer));
	}

	public void Defer()
	{
		ColorComponent.ChangeColor(new ColorComponent.ColorChangeArgs(EnvironmentColor, true, 0.0f));
	}
}
