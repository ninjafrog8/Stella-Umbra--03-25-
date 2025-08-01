using Godot;
using System;
using System.Linq;

public enum States {
	Idle, Record, Play, Reverse
}
public interface IRecording<T> where T : Node2D
{
	public T Target { get; set; }
	void Update(double delta);
	void Record();
	void EndRecording();
	void Pause();
	void Reset();
	void Reverse();
	void Playback();
	void OnLoop(Action action);
}

public partial class Recording<T> : Node, IRecording<T> where T : Node2D
{
	public States State = States.Idle;

	public T Target { get; set; }
	public double SnapshotTime = 0;

	public Timer Timer = new(); 
	
	public override void _Ready()
	{
		Target = GetParent() as T;
		AddChild(Timer);
		
		Record();
	}
	public virtual void Update(double delta)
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
	
	public virtual void Record() => State = States.Record;
	
	public virtual void EndRecording() {}
	public virtual void Pause() => State = States.Idle; //todo pause state

	public virtual void Reset() {
		SnapshotTime = 0;
	}
	public virtual void Reverse()
	{
		State = States.Reverse;
	}
	public virtual void Playback()
	{
		State = States.Play;
	}
	
	public void OnLoop(Action action)
	{
		Timer.WaitTime = SnapshotTime;
		Timer.Start();
		Timer.OneShot = false;
		Timer.Timeout += action;
	}
}