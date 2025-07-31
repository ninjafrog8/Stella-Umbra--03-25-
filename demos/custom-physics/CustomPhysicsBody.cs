using Godot;
using System;
using System.Linq;
using System.Numerics;
using Vector2 = Godot.Vector2;

[GlobalClass]
public partial class CustomPhysicsBody : CharacterBody2D
{
	public static readonly Vector2 Gravity = Vector2.Down * 980;
	public static readonly Vector2?[] ConstantForces = [Gravity];
	
	public Vector2?[] Forces = new Vector2?[20];

	[Export] public float Bouncyness = 0.6f;

	// rename this to impulse forces?
	public Vector2?[] ConstraintAdjustments = new Vector2?[20];
	
	public Vector2 PosBuffer;
	public PhysicsManagerAutoload PhysicsManager;

	
	public override void _Ready()
	{
		GetTree().DebugCollisionsHint = true;
		
		PhysicsManager = GetNode<PhysicsManagerAutoload>("/root/PhysicsManagerAutoload");

		PhysicsManager.PhysicsObjectProcess += Process;
		PhysicsManager.EnforceConstraintProcess += PhysicsConstraintStep;

		PosBuffer = GlobalPosition;
	}

	public Vector2 CalculateAcceleration()
	{
		Vector2 f = SolverMath.SumV(Forces) + SolverMath.SumV(ConstantForces);

		SolverMath.Clear(Forces);
		
		return f;
	}

	public void MouseImpulse(float magnitude = 5f) => ApplyImpulse(GlobalPosition.DirectionTo(GetGlobalMousePosition()) * magnitude);

	public virtual void Process(float deltaTime) =>
		ConcisePhysicsStep(deltaTime, CalculateAcceleration());
	
	public void PhysicsStep(float DeltaTime, Vector2 Acceleration)
	{
		Vector2 startPos = this.GlobalPosition;

		// todo use last delta time for more accuracy??

		Vector2 implicitVelocity = SolverMath.FromToV(PosBuffer, startPos) / DeltaTime;

		Vector2 deltaVelocity = Acceleration * DeltaTime;
		Vector2 relativePos = (deltaVelocity + implicitVelocity) * DeltaTime;

		//ConstraintAdjustments = [];

		KinematicCollision2D col = Move(relativePos);

		Vector2 endPos = GlobalPosition;

		PosBuffer = startPos;

		CollisionResponse(col, endPos, relativePos);
	}

	public virtual void CollisionResponse(KinematicCollision2D col, Vector2 endPos, Vector2 relativePos)
	{
		if (col != null)
		{
			PosBuffer = endPos - (relativePos.Bounce(col.GetNormal()) * Bouncyness); 
		}
	}

	public KinematicCollision2D Move(Vector2 movement)
	{
		return MoveAndCollide(movement, false, 0.08f, true);
	}

	public KinematicCollision2D MoveTo(Vector2 newPos)
	{
		return Move(newPos - GlobalPosition);	
	}

	public void ConcisePhysicsStep(float deltaTime, Vector2 acceleration)
	{
		// x_t+1 = 2x_t - x_t-1 + a_t
		// new_pos = 2x current_pos - 1x last_pos + acceleration
		
		Vector2 movement = GlobalPosition - PosBuffer + acceleration * deltaTime * deltaTime; 
		
		PosBuffer = GlobalPosition;
		
		KinematicCollision2D col = Move(movement);
		
		CollisionResponse(col, GlobalPosition, movement);;
	}
	
	public void PhysicsConstraintStep(float _DeltaTime)
	{
		var adjust = SolverMath.AverageV(ConstraintAdjustments);
		SolverMath.Clear(ConstraintAdjustments);
		
		Vector2 relativePos = adjust;

		GlobalPosition += relativePos;
	}

	public void ApplyForce(Vector2 force)
	{
		SolverMath.Insert(Forces, force);
	}
	
	public void ApplyImpulse(Vector2 force)
	{
		SolverMath.Insert(ConstraintAdjustments, force);
	}

	static class SolverMath
	{
		public static Vector2 SumV(Vector2?[] array) => array.Aggregate(
			Vector2.Zero,
			(acc, v) =>
			{
				if (v.HasValue) return acc + v.Value;
				return acc;
			}
		);

		public static Vector2 AverageV(Vector2?[] array) => SumV(array) / Math.Max(NonNullLength(array), 1);
		
		public static int NonNullLength(Vector2?[] array) => array.Count(v => v.HasValue);
		
		public static Vector2 FromToV(Vector2 from, Vector2 to) => to - from;
		
		public static void Insert(Vector2?[] array, Vector2 value)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].HasValue == false)
				{
					array[i] = value;
					break;
				}
			}
		}

		public static void Clear(Vector2?[] array)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].HasValue)
				{
					array[i] = null;
				}
			}
		}
	}
}