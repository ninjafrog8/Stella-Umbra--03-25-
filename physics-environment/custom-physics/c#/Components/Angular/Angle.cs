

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