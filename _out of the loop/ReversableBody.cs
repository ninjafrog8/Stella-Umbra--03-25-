using Godot;
using System;
using System.Linq;

public partial class ReversableBody : CustomPhysicsBody
{
	
	public bool Rev = false;
	public Recording Recording;
	public TimePlayback TimePlayback;
	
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
}

// todo 1. use left/right mouse click and arrow key input /more to stop, start and reverse 
// todo 2. interface for recording
// todo 3. body should have a reverse func that automatically does tuple deconstruct 
public partial class PhysicsBodyRecording : Recording
{
	public override void _Process(double delta)
	{
		base._Process(delta);
		
		ReversableBody t = Target as ReversableBody;
		if (Input.IsActionJustPressed("interact"))
		{
			(t.GlobalPosition, t.PosBuffer) = (t.PosBuffer, t.GlobalPosition);
			t.Rev = !t.Rev;
		}

		if (Input.IsActionJustPressed("left_click"))
		{
			t.ApplyImpulse(t.GlobalPosition.DirectionTo(t.GetGlobalMousePosition()) * 10);
		}
	}

	public override void Update()
	{
		switch (State)
		{
			case States.Record:
			{
				(Target as ReversableBody).Rev = false;
				break;
			}
			case States.Play:
			{
				(Target as ReversableBody).Rev = false;
				break;
			}
			case States.Reverse:
			{
				(Target as ReversableBody).Rev = true;
				break;
			}
		}
	}
	
	public override void Record() 
	{
		base.Record();
		Snapshots = new Transform2D[1] { Target.GlobalTransform };
	}

	public override void EndRecording()
	{
		base.EndRecording();
		Snapshots = Snapshots.Append( Target.GlobalTransform ).ToArray();
	}
	
	public override void Playback()
	{
		State = States.Play;
		Target.GlobalTransform = Snapshots[0];
	}
	public override void Reverse()
	{
		State = States.Reverse;
		Snapshots = Snapshots.Reverse().ToArray();
	}
}



