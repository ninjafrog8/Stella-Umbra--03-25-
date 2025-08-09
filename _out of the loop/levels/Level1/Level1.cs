using Godot;
using System;
using System.Threading;
using System.Threading.Tasks;

public partial class Level1 : BaseLevel
{
	/*
	[Export] public PlayerDetector EndAnim;
	[Export] public GlobalRecording GlobalRecording;
	[Export] public Color EnvironmentColor = Color.FromString("#0070e5", Colors.White);*/
	
	//6f01ec
	
	//[Export] public PlayerDetector StartRecording;
	[Export] public PlayerDetector TimeSlip;
	[Export] public ChangeEnvironment ChangeEnvironment;
	[Export] public Door door;
	
	[Export] public Chain ChainThing;
	public override void _Ready()
	{
		//StartRecording.OnDetect += (Player p) =>
		//{
		
		//};

		new Callable(GlobalRecording, nameof(GlobalRecording.Record)).CallDeferred();
		
		TimeSlip.OnDetect += (Player p) =>
		{
			// disconnect on slip todo color=age so you should be delayed
			p.GetNode<ColorComponent>("ColorComponent").syncGlobal = false;
			
			//GlobalRecording.Playback();
			
			GlobalRecording.PerRecording((r) => r.PlayOnce());
			//GlobalRecording.PerRecording((r) => r.OnPlayProcess(GetProcessDeltaTime()));;
			door.Reset();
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
