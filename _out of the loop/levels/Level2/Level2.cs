using Godot;
using System;
using System.Threading;
using System.Threading.Tasks;

public partial class Level2 : BaseLevel
{
	/*
	[Export] public PlayerDetector EndAnim;
	[Export] public GlobalRecording GlobalRecording;
	[Export] public Color EnvironmentColor = Color.FromString("#0070e5", Colors.White);*/
	//c38408
	
	[Export] public PlayerDetector StartRecord;
	[Export] public PlayerDetector EndRecord;
	[Export] public ChangeEnvironment ChangeEnvironment;
	
	[Export] public Door door;
	
	[Export] public Chain ChainThing;
	
	[Export] public AnimationPlayer AnimationPlayer;
	public override void _Ready()
	{
		AnimationPlayer.Play("move");
		/*StartRecord.OnDetect += (Player p) =>
		{
		};*/

		StartRecord.OnDetect += (Player p) =>
		{
			GlobalRecording.Record();
			
			p.GetNode<ColorRecording>("ColorComponent/PlayerColorRecording").EndRecording();
		};
		
		EndRecord.OnDetect += (Player p) =>
		{
			// disconnect on slip todo color=age so you should be delayed
			p.GetNode<ColorComponent>("ColorComponent").syncGlobal = false;
			
			GlobalRecording.Playback();
			
			//GlobalRecording.PerRecording((r) => r.PlayOnce());
			//GlobalRecording.PerRecording((r) => r.OnPlayProcess(GetProcessDeltaTime()));;
			//door.Reset();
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