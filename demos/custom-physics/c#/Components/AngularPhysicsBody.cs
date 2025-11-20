using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Vector2 = Godot.Vector2;

[GlobalClass]


public partial class AngularPhysicsBody : CustomPhysicsBody
{
	Vector2 CentreOfMass = Vector2.Zero;

	public override Vector2 Center
	{
		get { return GlobalPosition + CentreOfMass;  }
	}

	public Angle Rotation
	{ //note that this may be slightly more complex as the center of mass is not necessarily the origin
		get => GlobalRotationDegrees;
		set => GlobalRotationDegrees = (float)value;
	}
	
	public List<Angle> AngularForces = new();
	public List<Angle> AngularImpulses = new();
	public Vector2 LastAngle;
	
	public void ApplyAngularForce(Angle angle) =>
		AngularForces.Add(angle);
	public void ApplyAngularImpulse(Angle angle) =>
		AngularImpulses.Add(angle);
	
	//this should decompose the offset force into the linear force and the rotation based on its center of mass
	public void ApplyOffsetForce(OffsetForce offsetForce) {}  
	public void ApplyOffsetImpulse(OffsetForce offsetForce) {}
	
	//todo update collision response to use offset force 
	
	/// <summary>
	/// angle in degrees
	/// </summary>
	public readonly struct Angle
	{
		// maybe move to physicsutil or general util
		private readonly float value;

		public Angle(float angleDegrees)
		{
			value = angleDegrees % 360.0f;
		}
		public static implicit operator Angle(float value) => new Angle(value);

		public static explicit operator float(Angle angle) => angle.value;
		
		public static Angle operator +(Angle a, Angle b) =>
			new Angle(a.value + b.value);

		public static Angle operator -(Angle a, Angle b) =>
			new Angle(a.value - b.value);

		public override string ToString() => $"{value}°";
		
		
		//todo include stuff like wrapping, overloads, etc
	}
		
	//maybe move to physicsutl
	public readonly struct OffsetForce(Vector2 Offset, Vector2 Force);
}

