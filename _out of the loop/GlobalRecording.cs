using Godot;
using System;
using System.Linq;

public partial class GlobalRecording : Recording<Node2D>
{
	public BaseRecording[] RegisteredRecordings = [];
	public override void _Ready()
	{
		BaseRecording.RegisterRecording += (object? _, BaseRecording sender) =>
		{
			RegisteredRecordings = RegisteredRecordings.Append(sender).ToArray();
		};
	}


	public override void Record()
	{
		foreach (BaseRecording recording in SyncedRecordings()) recording.Record();
	}

	public override void Reverse()
	{
		foreach (BaseRecording recording in SyncedRecordings())
		{
			recording.Reverse();
		}
	}

	public override void Playback()
	{
		foreach (BaseRecording recording in SyncedRecordings())
		{
			recording.Playback();
		}
	}

	private BaseRecording[] SyncedRecordings() =>
		RegisteredRecordings.Where((recording => recording.SyncGlobal)).ToArray();
}
