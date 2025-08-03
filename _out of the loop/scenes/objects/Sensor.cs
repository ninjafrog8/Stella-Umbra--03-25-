
using Godot;

public partial class Sensor<T> : RayCast2D where T : Node
{
	[Export] public Line2D Line;

	public T? Target;
	public override void _Ready()
	{
		base._Ready();
	}
	public override void _Process(double delta)
	{
		base._Process(delta);
	}
}