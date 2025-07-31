using Godot;
using System;
using System.Linq;

public partial class TimePlayback : Node
{
	private Timer Timer;
	
	[Signal] public delegate void RecordAddEventHandler(Recording recording);
		
	[Signal] public delegate void RecordRemoveEventHandler(Recording recording);

	[Signal] public delegate void PlaybackEventHandler(Recording recording);


	public Recording[] TimeRecords = [];
	public override void _Ready()
	{
		RecordAdd += (Recording recording) => 
			TimeRecords = TimeRecords.Append(recording).ToArray();
		RecordRemove += (Recording recording) => 
			TimeRecords = TimeRecords.Where(r => r != recording).ToArray();
		
	}
	public override void _Process(double delta)
	{
		foreach (Recording recording in TimeRecords)
		{
			recording.Update(delta);
		}
	}
}

