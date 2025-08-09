using Godot;
using System;

public partial class ColorComponent : Node
{
	public Color currentColor;
	[Export] public bool syncGlobal = true;
	[Export] public bool disconnect = false;
	
	public record ColorChangeArgs(Color Color, bool IsGlobal, float Duration = 0.5f);
	
	/*private static EventHandler<ColorChangeArgs> _colorChanged;
	public static event EventHandler<ColorChangeArgs> ColorChanged
	{
		add => _colorChanged += value;
		remove => _colorChanged -= value;
	}*/

	public static event EventHandler<ColorChangeArgs> ColorChanged;

	/*public static void ClearColorChangedSubscribers()
	{
		_colorChanged = null; 
	} */

	public CanvasItem Target;

	public Action OnTargetChange = null;

	public override void _Ready()
	{
		Target = GetParent<CanvasItem>();
		
		ColorComponent.ColorChanged += OnColorChanged;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		ColorComponent.ColorChanged -= OnColorChanged;
	}

	public void OnColorChanged(object? _, ColorChangeArgs args)
	{
		if (syncGlobal && args.IsGlobal)
		{
			Set(args.Color, args.Duration);
			if (OnTargetChange != null) OnTargetChange();
			if (disconnect) syncGlobal = false;
		};
		/*
		Color lastEnvironmentColor = EnvironmentColor;
		if (currentColor == lastEnvironmentColor)
		{
			Set(newColor);;
		}
		else
		{
			Set(lastEnvironmentColor);
		}
		EnvironmentColor = newColor;*/
	}

	public Tween _tween = null;
	public void Set(Color color, float duration = 0.5f) 
	{
		currentColor = color;
		
		/*
		var tween = GetTree().CreateTween();
		tween.TweenProperty(Target, "modulate", color, duration)
			.SetTrans(Tween.TransitionType.Sine)
			.SetEase(Tween.EaseType.Out);*/

		TweenStuff.TweenOverride(
			Target,
			_tween,
			Target,
			"modulate",
			color, 
			duration, 
			Tween.TransitionType.Sine, 
			Tween.EaseType.Out
		);
	}	

	public static void ChangeColor(ColorChangeArgs args)
	{
		ColorComponent.ColorChanged?.Invoke(null, args);
	}
}
