using Godot;
using System;
using System.Linq;

public partial class TimePlaybackDEPRICATED : Node
{
	private Timer Timer;
	
	[Signal] public delegate void RecordAddEventHandler(BaseRecording recording);
		
	[Signal] public delegate void RecordRemoveEventHandler(BaseRecording recording);

	[Signal] public delegate void PlaybackEventHandler(BaseRecording recording);


	public BaseRecording[] TimeRecords = [];
	public override void _Ready()
	{
		RecordAdd += (BaseRecording recording) => 
			TimeRecords = TimeRecords.Append(recording).ToArray();
		RecordRemove += (BaseRecording recording) => 
			TimeRecords = TimeRecords.Where(r => r != recording).ToArray();
		
	}
	public override void _Process(double delta)
	{
		foreach (BaseRecording recording in TimeRecords)
		{
			recording.Update(delta);
			GD.Print(recording.Name, "recording");
		}
	}
}

