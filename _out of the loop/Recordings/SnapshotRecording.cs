using Godot;
using System;
using System.Linq;


public partial class SnapshotRecording : Recording<Player>
{
	public int SnapshotCursor = 0;
	public Transform2D[] Snapshots = [];
	public Player Projected { get; set; }

	public override int Priority { get => 5; }

	public override void _Ready()
	{
		
		Target = GetParent() as Player;
	
		if (Target.Real)
		{
			base._Ready();
			return;
		}
		QueueFree();

	}

	public override void OnRecordProcess(double delta)
	{
		base.OnRecordProcess(delta);
		var transform = Target.GlobalTransform;
		Snapshots = Snapshots.Append(transform).ToArray();
	}

	public override void OnPlayProcess(double delta)
	{
		if (Snapshots.Length > 0)
		{
			Vector2 globalPos = Target.GlobalPosition;
			Transform2D transform = Snapshots[SnapshotCursor];
			
			Projected.GlobalTransform = transform;
			
			/*
			Target.GlobalPosition = globalPos;
			
			Target.Velocity = transform.Origin - globalPos;
			Target.MoveAndSlide();*/
			
			SnapshotCursor = (SnapshotCursor + 1) % Snapshots.Length;
		}
	}

	public override void Reset()
	{
		base.Reset();
		Snapshots = [];
		
		SnapshotCursor = 0;
		Projected.QueueFree();
		Projected = null;
	}
	
	public override void Playback()
	{
		base.Playback();
		// player
		if (Projected == null)
		{
			ColorComponent CComp = Target.GetNode<ColorComponent>("ColorComponent");
			
			// this is causing errors
			Projected = Target.Duplicate() as Player;
			
			CComp.Target = Projected;
			Projected.Real = false;
		}
		Target.GetParent().AddChild(Projected);

	}
	public override void Reverse()
	{
		base.Reverse();
		SnapshotCursor = Snapshots.Length - 1;
	}
}