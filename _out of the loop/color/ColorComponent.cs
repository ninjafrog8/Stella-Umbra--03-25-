using Godot;
using System;

public partial class ColorComponent : Node
{
	public Color currentColor = Color.FromString("#0070e5", Colors.White);
	public static event EventHandler<Color> ColorChanged;
	public CanvasItem Parent;

	public override void _Ready()
	{
		Parent = GetParent<CanvasItem>();
		
		ColorComponent.ColorChanged += OnColorChanged;
		OnColorChanged(null, currentColor);
	}

	public void OnColorChanged(object? _, Color newColor)
	{
		Parent.TopLevel = true;
		Parent.Modulate = newColor;
	}
}
