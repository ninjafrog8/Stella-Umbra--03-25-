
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
		startPos = GlobalPosition;
	}
	public void Activate()
	{
		isActivated = !isActivated;
		
		Vector2 targetPos = isActivated ? NewPos.GlobalPosition : startPos;
		
		if (tween != null) tween.Kill();
		tween = CreateTween();
		
		tween.TweenProperty(this, "global_position", targetPos, 1.0f)
			.SetTrans(Tween.TransitionType.Circ) 
			.SetEase(Tween.EaseType.Out);
	}

	public void Reset()
	{
		tween = TweenStuff.KillTween(tween);
		isActivated = false;
		GlobalPosition = startPos;
	}
}

class TweenStuff
{
	public static Tween TweenOverride(Node owner, Tween tween, GodotObject obj, string property, Variant value, double d = 0.5f, Tween.TransitionType trans = Tween.TransitionType.Circ, Tween.EaseType ease = Tween.EaseType.In)
	{
		if (tween != null) tween.Kill();
		tween = owner.CreateTween();
		
		tween.TweenProperty(obj, property, value, d)
			.SetTrans(trans) 
			.SetEase(ease);

		return tween;
	}

	public static Tween KillTween(Tween tween)
	{
		if (tween != null) tween.Kill();
		return null;
	}
}