using Godot;
using System;
using System.Threading;
using System.Threading.Tasks;

public interface ILevel
{
	public abstract Color EnvironmentColor { get; }
	
	public abstract PlayerDetector EndAnim { get;  }
	
	public abstract GlobalRecording GlobalRecording { get; }
}

public partial class BaseLevel : Node, ILevel
{
	[Export] private Color _environmentColor = Color.FromString("", Colors.White);
	[Export] private PlayerDetector _endAnim;
	[Export] private GlobalRecording _globalRecording;

	public Color EnvironmentColor {get => _environmentColor;}
	public PlayerDetector EndAnim {get => _endAnim;}
	public GlobalRecording GlobalRecording {get => _globalRecording;}
}