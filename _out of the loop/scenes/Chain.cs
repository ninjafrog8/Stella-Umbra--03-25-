using Godot;
using System;
using System.Linq;

public partial class Chain : Node2D
{
	private bool _hasPlayer;

	public bool HasPlayer
	{
		get => _hasPlayer;
		set {
			foreach (var po in _points)
			{
				/*
				po.SetCollisionLayerValue(2, false);
				po.SetCollisionLayerValue(7, value);
				po.SetCollisionMaskValue(8, !value);
				
				
				po.SetCollisionLayerValue(2, true);
				po.SetCollisionLayerValue(7, true);
				po.SetCollisionMaskValue(8, true);*/
			}
			_hasPlayer = value;
		}
	}
	
	[Export] private Line2D line;
	[Export] private ReversableBody startBall;
	[Export] private DistanceConstraint constraint;

	[Export] private Node2D target;
	[Export] private int number;

	private StaticBody2D pivot;

	private ReversableBody endBall;
	
	private ReversableBody[] _points;
	
	private Vector2 _startPos {get => startBall.GlobalPosition;}
	private Vector2 _endPos {get => endBall.GlobalPosition;}
	public override void _Ready()
	{
		pivot = GetNode<StaticBody2D>("Fix");
		
		Vector2 startPos = startBall.GlobalPosition;
		
		Vector2 entire = target.GlobalPosition - startPos;
		Vector2 dir = entire.Normalized();
		
		Vector2 singleMove = entire / number; 
		
		ReversableBody currentBall = startBall;
		
		DistanceConstraint currentConstraint = constraint.Duplicate() as DistanceConstraint;
		currentConstraint.Body1 = currentBall;
		_points = new[] {startBall};

		for (int i = 0; i <= number; i++)
		{
			
			//line.Points = line.Points.Append(currentBall.GlobalPosition).ToArray();
			currentConstraint.ConstraintLength = singleMove.Length();
			
			currentBall = currentBall.Duplicate() as ReversableBody;
			currentBall.GlobalPosition += singleMove;
			AddChild(currentBall);
			_points = _points.Append(currentBall).ToArray();
			endBall = currentBall;
			
			currentConstraint.Body2 = currentBall;
			currentConstraint.On = true;
			currentConstraint.GlobalPosition = Vector2.Zero;
			AddChild(currentConstraint);
			
			currentConstraint = currentConstraint.Duplicate() as DistanceConstraint;
			currentConstraint.Body1 = currentBall;
			
			
		}
		
		HasPlayer = false;
	}

	public override void _Process(double delta)
	{
		Menu.INS.SetKeyAvailability("AD", !HasPlayer);
		
		if (_startPos.DistanceSquaredTo(GlobalPosition) > 10)
		{
			HasPlayer = false;
			return;
		}
		
		Player p = Player.RealPlayer;
		
		Vector2 playerPos = p.GlobalPosition + Vector2.Up * 15;
		Vector2 pos = ClosestInLine(playerPos);
		
		if (HasPlayer)
		{
			float newX = float.Lerp(p.GlobalPosition.X, pos.X, 0.5f);
			Vector2 newPos = new Vector2(newX, p.GlobalPosition.Y);
			p.GlobalPosition = newPos;
			
			if (Input.IsActionJustPressed("jump"))
			{
				HasPlayer = false;
			}
			return;
		}

		float yPos = playerPos.Y;
		
		const int diff = 16; // -309.5 <- -116.5 -> -116.51
		if ((yPos > _startPos.Y - diff && yPos < _endPos.Y + diff) || (yPos > _endPos.Y - diff && yPos < _startPos.Y + diff))
		{

			PlayerAutoload.EmitInteraction(pos, player => { HasPlayer = true; });
		}
	}

	private Vector2 ClosestInLine(Vector2 to)
	{
		Vector2[] points = _points.Select(p => p.GlobalPosition).ToArray();
		
		//if (Player.RealPlayer.GlobalPosition.DistanceSquaredTo())
		

		points = points.OrderBy((v =>
		{
			return v.DistanceSquaredTo(to);
		})).ToArray();
		
		Vector2 pos = Geometry2D.GetClosestPointToSegment(to, points[0], points[1]);
		return pos;
	}

	public void Unfix()
	{
		pivot.SetCollisionLayerValue(24, false);

		GetTree().CreateTimer(0.5).Timeout += () =>
		{
			pivot.SetCollisionLayerValue(24, true);
		};
	}
}
