using Godot;
using System;

public partial class Particles : GpuParticles2D
{
	public PointLight2D Light;
	[Export] ColorComponent colorComponent;

	public override void _Ready()
	{
		
		Light = GetNode<PointLight2D>("Group/Color");

		
		colorComponent.OnTargetChange = (() =>
		{
			Color c = colorComponent.currentColor;
			Light.Color = c; //.Lightened(1 - c.V);
		});
	}
}
