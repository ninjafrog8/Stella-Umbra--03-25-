using Godot;
using System;
using System.Linq;

public partial class ReversableBody : CustomPhysicsBody
{
	public bool Rev = false;
	
	public PhysicsBodyRecording Recording;
	//public TimePlayback TimePlayback;

	public record BodySnapshot(Transform2D Transform, Vector2 PosBuffer, Vector2?[] ConstraintAdjustments)
	{
		public static BodySnapshot Default => new(Transform2D.Identity, Vector2.Zero, new Vector2?[20]);
		public static BodySnapshot From(CustomPhysicsBody body) => 
			new(body.GlobalTransform, body.LastPos, body.ConstraintAdjustments.ToArray());
		
		public void Apply(CustomPhysicsBody body)
		{
			body.GlobalTransform = Transform;
			body.LastPos = PosBuffer;
			body.ConstraintAdjustments = ConstraintAdjustments;
		}
	}
	
	public override void _Ready()
	{
		base._Ready();
		
		Record();
		
		//TimePlayback = GetNode<TimePlayback>("/root/TimePlayback");
	}

	public override void Process(float deltaTime)
	{
		Vector2 acceleration = CalculateAcceleration();
		ConcisePhysicsStep(Rev ? -deltaTime : deltaTime, acceleration);
	}
	public override float GetBouncyness() => (Rev ? (1.0f / Bouncyness) : Bouncyness);
	public void Record()
	{
		Recording = new PhysicsBodyRecording();
		AddChild(Recording);
		//TimePlayback.EmitSignal(nameof(TimePlayback.RecordAdd), Recording);
	}

	public void SetInverse(bool inverse)
	{
		if (inverse != Rev)
		{
			(GlobalPosition, LastPos) = (LastPos, GlobalPosition);
			Rev = !Rev;
		}
	}
}

// todo 1. use left/right mouse click and arrow key input /more to stop, start and reverse 
// todo 2. interface for recording
// todo 3. body should have a reverse func that automatically does tuple deconstruct 
public partial class PhysicsBodyRecording : Recording<ReversableBody>
{

	public ReversableBody.BodySnapshot StartSnapshot;
	public ReversableBody.BodySnapshot EndSnapshot;
	
	public override void _Ready()
	{
		base._Ready();
		
		//Record();
	}
	public override void _Process(double delta)
	{
		base._Process(delta);

		/*
		if (Input.IsActionJustPressed("left_click"))
		{
			Target.MouseImpulse();
		}*/
	}

	public override void Update(double delta)
	{
		/*
		if (Input.IsActionJustPressed("right_arrow"))
		{
			Playback();
		}
		else if (Input.IsActionJustPressed("left_arrow"))
		{
			Reverse();
		}
		
		if (Input.IsActionJustPressed("right_click"))
		{
			Reset();
			Record();
		}*/
		
		base.Update(delta);
	}
	
	public override void Record() 
	{
		base.Record();
		StartSnapshot = ReversableBody.BodySnapshot.From(Target);
	}

	public override void EndRecording()
	{
		EndSnapshot = ReversableBody.BodySnapshot.From(Target);
	}

	public bool resetEnd = true;
	public override void Playback()
	{
		EndRecording();
		State = States.Play;
		Target.SetInverse(false);

		if (resetEnd)
		{
			Action loopStart = () => { StartSnapshot.Apply(Target); };
			loopStart();

			OnLoop(loopStart);
		}
	}

	public override void PlayOnce()
	{
		resetEnd = false;
		base.PlayOnce();
	}

	public override void Reverse()
	{
		EndRecording();
		State = States.Reverse;
		Target.SetInverse(true);
		
		Action loopStart = () => {
			EndSnapshot.Apply(Target);;
		};
		loopStart();
		
		OnLoop(loopStart);
	}
	
}



