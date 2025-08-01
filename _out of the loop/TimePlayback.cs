using Godot;
using System;
using System.Linq;

public partial class TimePlayback : Node
{
	private Timer Timer;
	
	[Signal] public delegate void RecordAddEventHandler(Recording<Node2D> recording);
		
	[Signal] public delegate void RecordRemoveEventHandler(Recording<Node2D> recording);

	[Signal] public delegate void PlaybackEventHandler(Recording<Node2D> recording);


	public Recording<Node2D>[] TimeRecords = [];
	public override void _Ready()
	{
		RecordAdd += (Recording<Node2D> recording) => 
			TimeRecords = TimeRecords.Append(recording).ToArray();
		RecordRemove += (Recording<Node2D> recording) => 
			TimeRecords = TimeRecords.Where(r => r != recording).ToArray();
		
	}
	public override void _Process(double delta)
	{
		foreach (Recording<Node2D> recording in TimeRecords)
		{
			recording.Update(delta);
		}
	}
}

