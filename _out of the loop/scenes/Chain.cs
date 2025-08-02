using Godot;
using System;
using System.Linq;

public partial class Chain : Node2D
{
	[Export] private Line2D line;
	[Export] private ReversableBody startBall;
	[Export] private DistanceConstraint constraint;

	[Export] private Node2D target;
	[Export] private int number;

	private ReversableBody endBall;
	
	private Vector2 _startPos {get => startBall.GlobalPosition;}
	private Vector2 _endPos {get => endBall.GlobalPosition;}
	public override void _Ready()
	{
		Vector2 startPos = startBall.GlobalPosition;
		
		Vector2 entire = target.GlobalPosition - startPos;
		Vector2 dir = entire.Normalized();
		
		Vector2 singleMove = entire / number; 
		
		ReversableBody currentBall = startBall;
		
		DistanceConstraint currentConstraint = constraint.Duplicate() as DistanceConstraint;
		currentConstraint.Body1 = currentBall;
		//line.Points = [];

		for (int i = 0; i <= number; i++)
		{
			
			//line.Points = line.Points.Append(currentBall.GlobalPosition).ToArray();
			currentConstraint.ConstraintLength = singleMove.Length();
			
			currentBall = currentBall.Duplicate() as ReversableBody;
			currentBall.GlobalPosition += singleMove;
			AddChild(currentBall);
			endBall = currentBall;
			
			currentConstraint.Body2 = currentBall;
			currentConstraint.On = true;
			currentConstraint.GlobalPosition = Vector2.Zero;
			AddChild(currentConstraint);
			
			currentConstraint = currentConstraint.Duplicate() as DistanceConstraint;
			currentConstraint.Body1 = currentBall;
			
			
		}
	}

	public override void _Process(double delta)
	{
		//Geometry2D.GetClosestPointToSegment()
	}

	public void Unfix()
	{
		GetNode<StaticBody2D>("Fix").QueueFree();
	}
}
