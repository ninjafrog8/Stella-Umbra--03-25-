using Godot;
using System;
using System.Linq;


public partial class Recording : Node
{
	public enum States {
		Idle, Record, Play, Reverse
	}

	public States State = States.Idle;

	public Node2D Target;
	public Node2D Duplicate;

	public int SnapshotCursor = 0;
	public Transform2D[] Snapshots = [];
	public double SnapshotTime = 0;

	public Timer Timer = new(); 
	
	public override void _Ready()
	{
		Target = GetParent() as Node2D;
		
		AddChild(Timer);
	}
	public virtual void Update(double delta)
	{
		if (State == States.Record)
		{
			var transform = Target.GlobalTransform;
			Snapshots = Snapshots.Append(transform).ToArray();
			SnapshotTime += delta;
		}

		else if (State == States.Play)
		{
			if (Snapshots.Length > 0)
			{
				Transform2D transform = Snapshots[SnapshotCursor];
				Duplicate.GlobalTransform = transform;
				SnapshotCursor = (SnapshotCursor + 1) % Snapshots.Length;
			}
		}
	}
	
	public virtual void Record() => State = States.Record;
	
	public virtual void EndRecording() => State = States.Idle;
	public virtual void Pause() => State = States.Idle;

	public virtual void Reset() {
		Snapshots = [];
		SnapshotTime = 0;
	}
	
	public virtual void Reverse()
	{
		State = States.Reverse;
	}
	public virtual void Playback()
	{
		State = States.Play;
			
		// player
		if (Duplicate == null)
		{
			Duplicate = Target.Duplicate() as Node2D;
		}
		Target.GetParent().AddChild(Duplicate);
		
		
	}
	
	public void Loop(Action action)
	{
		Timer.WaitTime = SnapshotTime;
		Timer.Start();
		Timer.OneShot = false;
		Timer.Timeout += action;
	}
}

