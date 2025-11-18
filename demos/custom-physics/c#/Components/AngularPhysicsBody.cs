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
		get {}
		set {}
	}
	
	public List<Angle> AngularForces = new();
	public List<Angle> AngularImpulses = new();
	public Vector2 LastAngle;
	
	
	/// <summary>
	/// angle in degrees
	/// </summary>
	public record Angle(float angleDegrees)
	{
		// maybe move to physicsutil or general util
		//include stuff like wrapping, overloads, etc
	}
	
	//maybe move to physicsutl
	public record struct OffsetForce(Vector2 Offset, Vector2 Force );


	public void ApplyRotationalForce(Angle angle) {}
	public void ApplyRotationalImpulse(Angle angle) {}
	
	//this should decompose the offset force into the linear force and the rotation based on its center of mass
	public void ApplyOffsetForce(OffsetForce offsetForce) {}  
	public void ApplyOffsetImpulse(OffsetForce offsetForce) {}
	
	//todo update collision response to use offset force 
}