using Godot;
using System;

public partial class ColorComponent : Node
{
	public Color currentColor;
	[Export] public bool syncGlobal = true;
	
	public record ColorChangeArgs(Color Color, bool IsGlobal);
	public static event EventHandler<ColorChangeArgs> ColorChanged;
	public CanvasItem Target;

	public Action OnTargetChange = null;

	public override void _Ready()
	{
		Target = GetParent<CanvasItem>();
		
		ColorComponent.ColorChanged += OnColorChanged;
	}

	public void OnColorChanged(object? _, ColorChangeArgs args)
	{
		if (syncGlobal && args.IsGlobal)
		{
			Set(args.Color);
			if (OnTargetChange != null) OnTargetChange();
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
	
	public void Set(Color color) 
	{
		currentColor = color;
		Target.Modulate = color;
	}	

	public static void ChangeColor(ColorChangeArgs args)
	{
		ColorChanged?.Invoke(null, args);
	}
}
