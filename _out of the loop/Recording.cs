using Godot;
using System;
using System.Linq;

public enum States {
	Idle, Record, Play, Reverse
}

public interface IRecording<T> where T : Node2D
{
	public T Target { get; set; }
}

public abstract partial class BaseRecording : Node
{
	public abstract Node2D TargetNode { get; }
	
	public abstract void Update(double delta);
	public abstract void Record();
	public abstract void EndRecording();
	public abstract void Pause();
	public abstract void Reset();
	public abstract void Reverse();
	public abstract void Playback();
	public abstract void OnLoop(Action action);
}


public partial class Recording<T> : BaseRecording, IRecording<T> where T : Node2D
{
	public States State = States.Idle;

	public T Target { get; set; }
	public override Node2D TargetNode => Target;
	
	public double SnapshotTime = 0;

	public Timer Timer = new(); 
	
	public override void _Ready()
	{
		Target = GetParent() as T;
		AddChild(Timer);
		
		Record();
	}
	public override void Update(double delta)
	{
		switch (State)
		{
			case (States.Record):
			{
				OnRecordProcess(delta);
				break;
			}

			case (States.Play):
			{
				OnPlayProcess(delta);
				break;
			}
		}
	}

	public virtual void OnRecordProcess(double delta)
	{
		SnapshotTime += delta;
	}

	public virtual void OnPlayProcess(double delta) {}
	
	public override void Record() => State = States.Record;
	
	public override void EndRecording() {}
	public override void Pause() => State = States.Idle; //todo pause state

	public override void Reset() {
		SnapshotTime = 0;
	}
	public override void Reverse()
	{
		State = States.Reverse;
	}
	public override void Playback()
	{
		State = States.Play;
	}
	
	public override void OnLoop(Action action)
	{
		Timer.WaitTime = SnapshotTime;
		Timer.Start();
		Timer.OneShot = false;
		Timer.Timeout += action;
	}
}