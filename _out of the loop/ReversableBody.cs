using Godot;
using System;
using System.Linq;

public partial class ReversableBody : CustomPhysicsBody
{
	public bool Rev = false;
	public Recording Recording;
	public TimePlayback TimePlayback;

	public record BodySnapshot(Transform2D Transform, Vector2 PosBuffer, Vector2?[] ConstraintAdjustments)
	{
		public static BodySnapshot Default => new(Transform2D.Identity, Vector2.Zero, new Vector2?[20]);
		public static BodySnapshot From(CustomPhysicsBody body) => 
			new(body.GlobalTransform, body.PosBuffer, body.ConstraintAdjustments.ToArray());
		
		public void Apply(CustomPhysicsBody body)
		{
			body.GlobalTransform = Transform;
			body.PosBuffer = PosBuffer;
			body.ConstraintAdjustments = ConstraintAdjustments;
		}
	}
	
	public override void _Ready()
	{
		base._Ready();
		
		TimePlayback = GetNode<TimePlayback>("/root/TimePlayback");
		
		Record();
	}

	public override void Process(float deltaTime)
	{
		Vector2 acceleration = CalculateAcceleration();
		ConcisePhysicsStep(Rev ? -deltaTime: deltaTime, acceleration);
	}
	public override void CollisionResponse(KinematicCollision2D col, Vector2 endPos, Vector2 relativePos)
	{
		if (col != null)
		{
			PosBuffer = endPos - (relativePos.Bounce(col.GetNormal()) * (Rev ? (1.0f / Bouncyness) : Bouncyness)); 
		}
	}
	public void Record()
	{
		Recording = new PhysicsBodyRecording();
		AddChild(Recording);
		TimePlayback.EmitSignal(nameof(TimePlayback.RecordAdd), Recording);
	}

	public void SetInverse(bool inverse)
	{
		if (inverse != Rev)
		{
			(GlobalPosition, PosBuffer) = (PosBuffer, GlobalPosition);
			Rev = !Rev;
		}
	}
}

// todo 1. use left/right mouse click and arrow key input /more to stop, start and reverse 
// todo 2. interface for recording
// todo 3. body should have a reverse func that automatically does tuple deconstruct 
public partial class PhysicsBodyRecording : Recording
{
	private ReversableBody target;

	public ReversableBody.BodySnapshot StartSnapshot;
	public ReversableBody.BodySnapshot EndSnapshot;
	
	public override void _Ready()
	{
		base._Ready();
		
		if (!(Target is ReversableBody))
		{
			GD.PrintErr("Target is not a ReversableBody");
		}
		
		target = Target as ReversableBody;
		
		Record();
	}
	public override void _Process(double delta)
	{
		base._Process(delta);

		if (Input.IsActionJustPressed("left_click"))
		{
			target.MouseImpulse();
		}
	}

	public override void Update(double delta)
	{
		
		switch (State)
		{
			case States.Record:
			{
				SnapshotTime += delta;
				if (Input.IsActionJustPressed("right_arrow"))
				{
					Playback();
				}
				else if (Input.IsActionJustPressed("left_arrow"))
				{
					Reverse();
				}
				
				break;
			}
			case States.Play:
			{
				break;
			}
			case States.Reverse:
			{
				break;
			}
			
			case States.Idle:
				if (Input.IsActionJustPressed("right_click"))
					{
						Record();
					}

				break;
		}
	}
	
	public override void Record() 
	{
		base.Record();
		StartSnapshot = ReversableBody.BodySnapshot.From(target);
	}

	public override void EndRecording()
	{
		EndSnapshot = ReversableBody.BodySnapshot.From(target);
	}
	
	public override void Playback()
	{
		EndRecording();
		State = States.Play;
		target.SetInverse(false);

		Action loopStart = () => {
			StartSnapshot.Apply(target);
		};
		loopStart();
			
		Loop(loopStart);
	}
	public override void Reverse()
	{
		EndRecording();
		State = States.Reverse;
		target.SetInverse(true);
		
		Action loopStart = () => {
			EndSnapshot.Apply(target);;
		};
		loopStart();
		
		Loop(loopStart);
	}
	
}



