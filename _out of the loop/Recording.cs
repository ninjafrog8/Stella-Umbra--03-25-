using Godot;
using System;
using System.Linq;


public partial class Recording : RefCounted
{
	public enum States {
		Record, Play
	}

	public States State = States.Record;

	public Node2D Target;
	public Node2D Duplicate;

	public int SnapshotCursor = 0;
	public Transform2D[] Snapshots = [];

	public Recording() {}
		
	public void Init(Node2D target) => Target = target;
	public void Update()
	{
		if (State == States.Record)
		{
			var transform = Target.GlobalTransform;
			Snapshots = Snapshots.Append(transform).ToArray();
		}

		else if (State == States.Play)
		{
			if (Snapshots.Length > 0)
			{
				Transform2D transform = Snapshots[SnapshotCursor];
				Duplicate.GlobalTransform = transform;
				SnapshotCursor = (SnapshotCursor + 1) % Snapshots.Length;
			}
		}
			
	}
	public void Playback()
	{
		State = States.Play;
			
		if (Duplicate == null)
		{
			Duplicate = Target.Duplicate() as Node2D;
		}
		Target.GetParent().AddChild(Duplicate);
	}
}


