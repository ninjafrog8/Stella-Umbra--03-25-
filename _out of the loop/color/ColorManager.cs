using Godot;
using System;
using Environment = Godot.Environment;

public partial class ColorManager : Node
{
	public static ColorManager Instance;
	public Color EnvironmentColor = Color.FromString("#0070e5", Colors.White);

	public override void _Ready()
	{
		ColorManager.Instance = this;

		void Set(object? sender, Color color)
		{
			EnvironmentColor = color;
		}
		
		ColorComponent.ColorChanged += Set;
		
		ColorComponent.ChangeColor(EnvironmentColor);
	}
}	
