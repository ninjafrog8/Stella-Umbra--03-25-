using Godot;
using System;

public partial class TimeSlip : PlayerDetector
{

	[Export] GpuParticles2D Particles;

	public override void SelfOnDetectPlayer(Player _)
	{
		Particles.Emitting = false;

		PointLight2D l = Particles.GetNode<PointLight2D>("PointLight2D");

		GetTree().CreateTween().TweenProperty(l, "scale", Vector2.Zero, Particles.Lifetime)
			.SetTrans(Tween.TransitionType.Expo)
			.SetEase(Tween.EaseType.In);
	}
}