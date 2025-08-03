using Godot;
using System;
using System.Collections.Generic;
using System.Linq;


public partial class ColorRecording: Recording<ColorComponent>
{
	
	public SortedDictionary<double, Color> Timeline = new();

	private double _lastChange = -1.0;

	public override void _Ready()
	{
		base._Ready();
		Target.OnTargetChange = ColorChanged;
		
	}

	public void ColorChanged()
	{
		
		if (State == States.Record)
		{
			Timeline[SnapshotTime] = Target.currentColor;
		};
	}
	
	public override void Record()
	{
		base.Record();
		Timeline = new();
		ColorChanged();
	}

	public override void Playback()
	{
		_lastChange = -1.0;
		base.Playback();
		OnLoop(null);
	}

	public override void OnPlayProcess(double delta)
	{
		base.OnPlayProcess(delta);

		Color? newCol = null;
		foreach (var (time, color) in Timeline)
		{
			double current = ElapsedTime();
			if (current >= time)
			{
				if (_lastChange < time)
				{
					_lastChange = time;
					newCol = color;
				}
			}
		}
		if (newCol.HasValue)
		{
			Target.Set(newCol.Value);
		};
	}
	
	private double ElapsedTime() => SnapshotTime - Timer.TimeLeft;
}