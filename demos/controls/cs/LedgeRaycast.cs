using Godot;
using System;

public partial class LedgeRaycast : RayCast2D
{
	/// <summary>
	/// Returns the vertical distance between this raycast and its collision point.
	/// Returns -1 if not colliding.
	/// </summary>
	public float VaultDistance()
	{
		if (IsColliding())
		{
			return Mathf.Abs(GlobalPosition.Y - GetCollisionPoint().Y);
		}
		return -1.0f;
	}

	/// <summary>
	/// Checks if the vault distance is within a valid range based on player height.
	/// </summary>
	public bool ValidDistance(float playerHeight)
	{
		float d = VaultDistance();
		return d > playerHeight && d < playerHeight * 2f;
	}

	/// <summary>
	/// Returns the collision point if available.
	/// </summary>
	public Vector2 TargetPoint()
	{
		ForceRaycastUpdate();
		return GetCollisionPoint();
	}
}