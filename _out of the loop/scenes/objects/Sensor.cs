
using System;
using Godot;


public partial class Sensor : BaseSensor<CustomPhysicsBody> {}

public partial class BaseSensor<T> : RayCast2D where T : Node
{
	[Export] public Line2D Line;
	[Export] public bool oneShot = false; 
	
	private bool _isHitting = false;
	private GodotObject _lastObj = null;
	
	// to be connected to by another node
	public Action<T> OnEnterDetect = null;
	public Action<T> OnExitDetect = null;

	public override void _Ready()
	{
		//Line.Points = new Vector2[] { Vector2.Zero, GetTargetPosition()};
	}
	
	public override void _Process(double delta)
	{
		Vector2 end = IsColliding() ? GetCollisionPoint() : GlobalPosition + GetTargetPosition();
		Line.Points = new Vector2[] { Vector2.Zero, end - Line.GlobalPosition};
		
		if (IsColliderTarget(GetCollider())) // view of the object
		{
			if (_isHitting == false)
			{
				_isHitting = true;
				OnEnter(GetCollider() as T);
			}
		}
		else // no view of the object
		{
			if (_isHitting == true)
			{
				//if (!oneShot) _isHitting = false;

				_isHitting = false;
				OnExit(_lastObj as T);
			}
		}
		
		_lastObj = GetCollider();


	}

	public virtual bool IsColliderTarget(GodotObject col) => (col is T);

	public virtual void OnEnter(T obj) 
	{
		SetDisplay(true);
		GD.Print("object");
		if (OnEnterDetect != null) OnEnterDetect(obj);
	}

	public virtual void OnExit(T obj)
	{
		SetDisplay(false);
		GD.Print("object left");
		if (OnExitDetect != null) OnExitDetect(obj);
	}

	Tween tweenWidth = null;
	Tween tweenColor = null;
	public void SetDisplay(bool colliding)
	{
		tweenWidth = TweenStuff.TweenOverride(
			this, 
			tweenWidth, 
			Line,
			"width",
			colliding ? 6f : 2f,
			0.5f,
			Tween.TransitionType.Quart,
			Tween.EaseType.Out
		);
		
		tweenColor = TweenStuff.TweenOverride(
			this, 
			tweenColor, 
			Line,
			"default_color",
			colliding ? Color.FromString("#acacac", Colors.WhiteSmoke) : Color.FromString("#1c1c1c", Colors.Black),
			0.5f,
			Tween.TransitionType.Quart,
			Tween.EaseType.Out
		);
	}

}