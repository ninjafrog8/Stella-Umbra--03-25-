

using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public static class UtilV
{
	public static Vector2 SumV(List<Vector2> array) => array.Aggregate(
		Vector2.Zero,
		(acc, v) => acc + v
	);

	public static Vector2 AverageV(List<Vector2> array) => SumV(array) / Math.Max(array.Count, 1);
	
	public static Vector2 FromToV(Vector2 from, Vector2 to) => to - from;
}


public static class PhysicsUtil
{
	public static List<Vector2> NodePositions(List<CustomPhysicsBody> nodes) => nodes.ConvertAll(x => x.GlobalPosition);

	public static float AreaOfPolygon(List<Vector2> points)
	{
		float area = 0.0f;
		int count = points.Count;
		for (int i = 0; i < count; i++)
		{
			Vector2 p1 = points[i];
			Vector2 p2 = points[(i + 1) % count];
			area += (p1.X * p2.Y) - (p2.X * p1.Y);
		}

		return Math.Abs(area) * 0.5f;
	}
	
	
	public static PhysicsManagerAutoload GetPhysicsManager(Node TreeNode)
	{

		PhysicsManagerAutoload PhysicsManager; 
		
		PhysicsManager = TreeNode.GetNodeOrNull<PhysicsManagerAutoload>("/root/PhysicsManagerAutoload");
		if (PhysicsManager == null)
		{
			GD.PushError("PhysicsManagerAutoload not found.");
		}

		return PhysicsManager;
	}
}
