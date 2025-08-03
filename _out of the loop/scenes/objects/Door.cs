
using Godot;

public interface IComponent
{
	public abstract void Activate();
}

public partial class Door : AnimatableBody2D, IComponent
{
	Tween tween;
	
	bool isActivated = false;
	[Export] public Node2D NewPos;
	public Vector2 startPos;

	public override void _Ready()
	{
		tween = CreateTween();
	}
	public void Activate()
	{
		isActivated = !isActivated;
		
		Vector2 targetPos = isActivated ? NewPos.GlobalPosition : startPos;
		
		tween.Kill();
		tween.TweenProperty(this, "globalPosition", targetPos, 0.5f)
			.SetTrans(Tween.TransitionType.Elastic) 
			.SetEase(Tween.EaseType.In);
	}
}