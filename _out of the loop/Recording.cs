using Godot;
using System;
using System.Linq;

public enum States {
	Idle, Record, Play, Reverse
}

public interface IRecording<T> where T : Node
{
	public T Target { get; set; }
}

public abstract partial class BaseRecording : Node
{
	
	public static event EventHandler<BaseRecording> RegisterRecording;

	public static void Register(BaseRecording sender) => RegisterRecording?.Invoke(sender, sender);
	public abstract Node TargetNode { get; }
	public abstract bool SyncGlobal { get; set;  }
	
	public abstract int Priority { get; }
	
	/// <summary>
	///  called every frame
	/// </summary>
	/// <param name="delta"></param>
	public abstract void Update(double delta);
	/// <summary>
	/// called once to start a recording
	/// </summary>
	public abstract void Record();
	
	/// <summary>
	/// called once to end a recording
	/// </summary>
	public abstract void EndRecording();
	
	/// <summary>
	/// called once to stop recording, but could be unpaused to continue
	/// </summary>
	public abstract void Pause();
	
	/// <summary>
	/// removes recording data
	/// </summary>
	public abstract void Reset();
	
	/// <summary>
	/// called once to play recording backwards
	/// </summary>
	public abstract void Reverse();
	
	/// <summary>
	/// called once to play the recording forwards
	/// </summary>
	public abstract void Playback();
	
	/// <summary>
	/// calls this action once for every 'snapshot time' time passed, should be implemented at the start of playback/reverse
	/// </summary>
	/// <param name="action"></param>
	public abstract void OnLoop(Action action);
}


public partial class Recording<T> : BaseRecording, IRecording<T> where T : Node
{
	[Export] public bool ExportSyncGlobal = false;
	
	public override bool SyncGlobal
	{
		get => ExportSyncGlobal;
		set => ExportSyncGlobal = value;
	}
	
	public override int Priority { get => 0; }
	
	public States State = States.Idle;

	public T Target { get; set; }
	public override Node TargetNode => Target;
	
	public double SnapshotTime = 0;

	public Timer Timer = new(); 
	
	public override void _Ready()
	{
		Target = GetParent() as T;
		AddChild(Timer);
		
		CallDeferred(nameof(_Register));
	}

	public virtual void _Register()
	{
		BaseRecording.Register(this);;
	}
	
	public override void _Process(double delta) => Update(delta);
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
		Timer.OneShot = false;
		Timer.Start();
		if (action != null) Timer.Timeout += action;
	}
}