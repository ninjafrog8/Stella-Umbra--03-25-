using Godot;
using System;

public partial class ColorComponent : Node
{
	[Export] public Color currentColor = Color.FromString("#0070e5", Colors.White);
	public Color EnvironmentColor;
	
	public static event EventHandler<Color> ColorChanged;
	public CanvasItem Parent;

	public override void _Ready()
	{
		Parent = GetParent<CanvasItem>();
		
		ColorComponent.ColorChanged += OnColorChanged;
		Set(currentColor);
	}

	public void OnColorChanged(object? _, Color newColor)
	{
		Set(newColor);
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
		Parent.Modulate = color;
	}	

	public static void ChangeColor(Color newColor)
	{
		ColorChanged?.Invoke(null, newColor);
	}
}
