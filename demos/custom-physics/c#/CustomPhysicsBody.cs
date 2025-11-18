using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Vector2 = Godot.Vector2;

[GlobalClass]
public partial class CustomPhysicsBody : CharacterBody2D, MyPhysicsObject
{
	public static readonly Vector2 Gravity = Vector2.Down * 980;
	public static readonly List<Vector2> ConstantForces = [Gravity];

	public List<Vector2> Forces = new();

	[Export] public float Bouncyness = 0.6f;
	[Export] public float Mass = 1.0f;

	// rename this to impulse forces?
	public List<Vector2> ConstraintAdjustments = new();

	public Vector2 LastPos;
	public PhysicsManagerAutoload PhysicsManager;
	
	public Vector2 Center
	{
		get { return GlobalPosition; }
	}

	public override void _Ready()
	{
		PhysicsManager = PhysicsUtil.GetPhysicsManager(this);
		PhysicsManager.PhysicsObjectProcess += Process;
		PhysicsManager.EnforceConstraintProcess += PhysicsConstraintStep;

		LastPos = GlobalPosition;
	}

	public override void _ExitTree()
	{
		PhysicsManager.PhysicsObjectProcess -= Process;
		PhysicsManager.EnforceConstraintProcess -= PhysicsConstraintStep;
	}

	public Vector2 PopAcceleration()
	{
		// Vector2 f = SolverMath.SumV(Forces) + SolverMath.SumV(ConstantForces);
		Vector2 f = UtilV.SumV(Forces) + UtilV.SumV(ConstantForces);

		// SolverMath.Clear(Forces);
		Forces.Clear();

		return f;
	}

	public void MouseImpulse(float magnitude = 5f) =>
		ApplyImpulse(GlobalPosition.DirectionTo(GetGlobalMousePosition()) * magnitude);

	public virtual void Process(float deltaTime)
	{
		ConcisePhysicsStep(deltaTime, PopAcceleration());
	}

	public void PhysicsStep(float deltaTime, Vector2 acceleration)
	{
		Vector2 startPos = this.GlobalPosition;

		// todo use last delta time for more accuracy??

		Vector2 implicitVelocity = UtilV.FromToV(LastPos, startPos) / deltaTime;

		Vector2 deltaVelocity = acceleration * deltaTime;
		Vector2 displacement = (deltaVelocity + implicitVelocity) * deltaTime;

		//ConstraintAdjustments = [];

		KinematicCollision2D col = Move(displacement);

		Vector2 endPos = GlobalPosition;

		LastPos = startPos;

		CollisionResponse(col, displacement);
		
	}

	public virtual void CollisionResponse(KinematicCollision2D col, Vector2 relativePos)
	{
		if (col == null) return;

		Vector2 colNormal = col.GetNormal();

		if (col.GetCollider() is CustomPhysicsBody)
		{
			CustomPhysicsBody body = col.GetCollider() as CustomPhysicsBody;

			Vector2 relative = (GetDisplacement() - body.GetDisplacement());
			float combinedBounce = 0.5f * (body.Bouncyness + Bouncyness); // (b1 * m1 + b2 * m2) / (m1 + m2) with mass?

			body.ApplyImpulse(relative.Bounce(colNormal) * -combinedBounce * 0.5f);
		}
		else
		{
			// set velocity
			
			//ApplyImpulse(GetDisplacement().Bounce(colNormal) * GetBouncyness()); is very unstable
			
			OverrideDisplacement(relativePos.Bounce(colNormal) * GetBouncyness());

		}
	}

	public virtual float GetBouncyness() => 
		Bouncyness; //todo get/setter

	public KinematicCollision2D Move(Vector2 movement) =>
		MoveAndCollide(movement, false, 0.08f, true);

	public KinematicCollision2D MoveTo(Vector2 newPos) => 
		Move(newPos - GlobalPosition);

	public virtual void ConcisePhysicsStep(float deltaTime, Vector2 acceleration)
	{
		// x_t+1 = 2x_t - x_t-1 + a_t
		// new_pos = 2x current_pos - 1x last_pos + acceleration

		Vector2 velocity = (GlobalPosition - LastPos) / deltaTime;

		Vector2 movement = GlobalPosition - LastPos + acceleration * deltaTime * deltaTime;
		LastPos = GlobalPosition;

		KinematicCollision2D col = Move(movement);
		CollisionResponse(col, movement);
	}

	public void PhysicsConstraintStep(float _DeltaTime)
	{
		var adjust = UtilV.AverageV(ConstraintAdjustments);
		ConstraintAdjustments.Clear();

		Vector2 relativePos = adjust;

		GlobalPosition += relativePos;
	}

	public void ApplyForce(Vector2 force) => 
		Forces.Add(force);

	public void ApplyImpulse(Vector2 force) => 
		ConstraintAdjustments.Add(force);

	public void OverrideVelocity(Vector2 velocity, float deltaTime) =>
		OverrideDisplacement(velocity * deltaTime);

	public void OverrideDisplacement(Vector2 displacement) =>
		LastPos = GlobalPosition - displacement;

	public Vector2 GetVelocity(Vector2 deltaTime) => 
		GetDisplacement() / deltaTime;
	public Vector2 GetDisplacement() => 
		GlobalPosition - LastPos;

}