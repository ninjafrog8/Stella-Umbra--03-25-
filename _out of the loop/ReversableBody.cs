using Godot;
using System;

public partial class ReversableBody : CustomPhysicsBody
{
	
	public bool Rev = false;

	public override void Process(float DeltaTime)
	{
		Vector2 acceleration = CalculateAcceleration();
		ConcisePhysicsStep(Rev ? -DeltaTime: DeltaTime, acceleration);

		if (Input.IsActionJustPressed("interact"))
		{
			Vector2 b = GlobalPosition;
			GlobalPosition = PosBuffer;
			PosBuffer = b;
			Rev = !Rev;
		}

		if (Input.IsActionJustPressed("left_click"))
		{
			ApplyImpulse(GlobalPosition.DirectionTo(GetGlobalMousePosition()) * 10);
		}
	}
	public override void CollisionResponse(KinematicCollision2D col, Vector2 endPos, Vector2 relativePos)
	{
		if (col != null)
		{
			PosBuffer = endPos - (relativePos.Bounce(col.GetNormal()) * (Rev ? (1.0f / Bouncyness) : Bouncyness)); 
		}
	}
}

