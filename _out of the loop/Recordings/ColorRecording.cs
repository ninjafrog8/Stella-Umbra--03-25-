using Godot;
using System;
using System.Collections.Generic;
using System.Linq;


public partial class ColorRecording: Recording<ColorComponent>
{
	
	public Dictionary<double, Color> Timeline = new();

	private double _lastChange = -1.0;

	public override void _Ready()
	{
		base._Ready();
		Target.OnParentChange = ColorChanged;
	}

	public void ColorChanged()
	{
		if (State == States.Record) Timeline[SnapshotTime] = Target.currentColor;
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
		
		foreach (var (time, color) in Timeline)
		{
			if (ElapsedTime() >= time)
			{
				if (_lastChange < time)
				{
					_lastChange = time;
					Target.Set(color);
				}
				else break;
			}
		}
	}
	
	private double ElapsedTime() => SnapshotTime - Timer.TimeLeft;
}