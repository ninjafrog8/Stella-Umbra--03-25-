
using Godot;

public interface IComponent
{
	public abstract void Activate();
}

public partial class Door : AnimatableBody2D, IComponent
{
	Tween tween = null;
	
	bool isActivated = false;
	[Export] public Node2D NewPos;
	public Vector2 startPos;

	public override void _Ready()
	{

	}
	public void Activate()
	{
		isActivated = !isActivated;
		
		Vector2 targetPos = isActivated ? NewPos.GlobalPosition : startPos;
		
		if (tween != null) tween.Kill();
		tween = CreateTween();
		
		tween.TweenProperty(this, "global_position", targetPos, 3.0f)
			.SetTrans(Tween.TransitionType.Circ) 
			.SetEase(Tween.EaseType.In);
	}
}