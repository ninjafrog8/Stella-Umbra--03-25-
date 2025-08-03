using Godot;
using System;
using System.Collections.Generic;
using System.Linq;



public partial class GlobalRecording : Recording<Node2D>
{
	public BaseRecording[] RegisteredRecordings = [];
	
	/*public Color startColor;
	public Color currentColor;*/
	
	public override void _Ready()
	{
		BaseRecording.RegisterRecording += (object? _, BaseRecording sender) =>
		{
			RegisteredRecordings = RegisteredRecordings.Append(sender).ToArray();
		};

		/* use color component??
		ColorComponent.ColorChanged += (object? _, ColorComponent.ColorChangeArgs args) =>
		{
			if (args.IsGlobal) currentColor = args.Color;
		};*/
	}


	public override void Record()
	{
		//startColor = currentColor;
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
		//ColorComponent.ChangeColor(new ColorComponent.ColorChangeArgs(startColor, true));
		
		foreach (BaseRecording recording in SyncedRecordings())
		{
			recording.Playback();
		}
	}

	public void PerRecording(Action<BaseRecording> action)
	{
		foreach (BaseRecording recording in SyncedRecordings())
		{
			action(recording);
		}
	}

	private BaseRecording[] SyncedRecordings() =>
		RegisteredRecordings.Where
		((recording => recording.SyncGlobal)).OrderByDescending
			((recording => recording.Priority)).ToArray();
	
	private static EventHandler<ColorComponent.ColorChangeArgs> _colorChanged;

	public static event EventHandler<ColorComponent.ColorChangeArgs> ColorChanged
	{
		add => _colorChanged += value;
		remove => _colorChanged -= value;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		//ColorComponent.ClearColorChangedSubscribers();
	}
}	
