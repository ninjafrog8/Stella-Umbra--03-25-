
using Godot;

public partial class Button : Node2D
{
	[Export] public AnimationPlayer Anim;
	[Export] public Door Comp;
	public override void _Ready()
	{
		
	}
	public override void _Process(double delta)
	{
		PlayerAutoload.EmitInteraction(GlobalPosition, player =>
		{
			Comp.Activate();
			
			if (Anim != null) Anim.Play("Anim");
		});
	}
}