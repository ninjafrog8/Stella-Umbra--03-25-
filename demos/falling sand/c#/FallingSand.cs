using Godot;

namespace FallingSand
{
	public partial class FallingSand : Node2D
	{
		public override void _Ready()
		{
			GD.Print("Hello World!");   
		}

		public override void _Process(double delta)
		{
			
		}
	}
}

namespace FallingSand.SimData {
	interface Matrix
	{
		public Vector2I Size { get; }
	}
	
	public class StateMatrix : Matrix
	{
		public Vector2I Size { get; }
		private State[,] Data { get; }
		public StateMatrix(Vector2I size)
		{
			Size = size;
			Data = new State[size.X, size.Y];
		}
		public State this[Vector2I pos]
		{
			get => this[pos.X, pos.Y];
			set => this[pos.X, pos.Y] = value;
		}
		public State this[int x, int y]
		{
			get => Data[y, x];
			set => Data[y, x] = value;
		}
			
	}

	public enum Material {Empty, Sand, Water}
	public record State {int material; Color color; }
}