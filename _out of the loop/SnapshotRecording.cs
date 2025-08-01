using Godot;
using System;
using System.Linq;


public partial class SnapshotRecording : Recording<CharacterBody2D>
{
	public int SnapshotCursor = 0;
	public Transform2D[] Snapshots = [];
	public CharacterBody2D Projected { get; set; }

	public override void OnRecordProcess(double delta)
	{
		base.OnRecordProcess(delta);
		var transform = Target.GlobalTransform;
		Snapshots = Snapshots.Append(transform).ToArray();
		SnapshotTime += delta;
	}

	public override void OnPlayProcess(double delta)
	{
		if (Snapshots.Length > 0)
		{
			Vector2 globalPos = Target.GlobalPosition;
			Transform2D transform = Snapshots[SnapshotCursor];
			
			Projected.GlobalTransform = transform;
			Target.GlobalPosition = globalPos;
			
			Target.Velocity = transform.Origin - globalPos;
			Target.MoveAndSlide();
			
			SnapshotCursor = (SnapshotCursor + 1) % Snapshots.Length;
		}
	}

	public override void Reset()
	{
		base.Reset();
		Snapshots = [];
	}
	
	public override void Playback()
	{
		base.Playback();
		// player
		if (Projected == null)
		{
			Projected = Target.Duplicate() as CharacterBody2D;
		}
		Target.GetParent().AddChild(Projected);

	}
	public override void Reverse()
	{
		base.Reverse();
		SnapshotCursor = Snapshots.Length - 1;
	}
}