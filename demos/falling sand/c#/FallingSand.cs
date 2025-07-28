using System;
using FallingSand.Pixel;
using FallingSand.SimData;
using Godot;

namespace FallingSand
{
	public partial class FallingSand : Node2D
	{
		private Sim Sim;
		private const float DisplaySize = 4;
		
		// sprite texture must be UN centered
		private Sprite2D Sprite;

		private DrawPixels Draw;
		public override void _Ready()

		{
			Sim = Sim.FromSize((Vector2I)(GetViewportRect().Size / DisplaySize).Round());
			Sprite = GetNode<Sprite2D>("Sprite2D");
			Sprite.Scale = Vector2.One * DisplaySize;
			
			Draw = new DrawPixels(this);
			
		}

		public override void _Process(double delta)
		{
			Draw.DrawWithMouse();
			
			Sim.Update();
			
			Sprite.Texture = Sim.Matrix.AsTexture(new Image());
		}

		private class DrawPixels
		{
			private FallingSand Parent;
			private Vector2I? LastPos;  
			
			public DrawPixels(FallingSand parent)
			{
				Parent = parent;
			}
			public void DrawWithMouse()
			{
				Vector2I? pos = GetMousePos();

				if (pos.HasValue && LastPos.HasValue && Input.IsActionPressed("left_click"))
				{
					foreach (Vector2I point in Geometry2D.BresenhamLine(pos.Value, LastPos.Value))
					{
						Parent.Sim.Matrix[point] = new Pixel.State(Pixel.MaterialType.Sand, new CompactColor(255, 0, 0));
					}
				}
				LastPos = pos;
			}

			private Vector2I? GetMousePos()
			{
				Vector2I pos = GlobalToSimPos(Parent.GetGlobalMousePosition());
				if (Parent.Sim.Matrix.Rect.HasPoint(pos))
				{
					return pos;
				}

				return null;
			}
		}

		static Vector2I GlobalToSimPos(Vector2 pos)
		{
			return (Vector2I)(pos / DisplaySize).Round();
		}
	}

	public class Sim
	{
		public StateMatrix Matrix { get; }
		private bool _processTurn = false;

		public Sim(StateMatrix matrix)
		{
			Matrix = matrix;
		}
		
		public static Sim FromSize(Vector2I size)
		{
			StateMatrix matrix = new StateMatrix(size);
			return new Sim(matrix);
		}
		
		public void Update()
		{
			// make (reversable) rect iterator
			for (int x = 0; x < Matrix.Size.X; x++)
			{
				//for (int y = Matrix.Size.Y - 1; y >= 0; y--)
				for (int y = 0; y < Matrix.Size.Y; y++)
				{
					Vector2I pos = new Vector2I(x, y);
					Pixel.State state = Matrix[pos];

					if (state.processed == _processTurn)
					{
						Vector2I newPos = UpdatePixel(pos, state);
						Matrix[newPos] = state with { processed = !_processTurn };
					}
				}
			}

			_processTurn = !(_processTurn);
		}

		private Vector2I UpdatePixel(Vector2I pos, Pixel.State state)
		{
			switch (state.Material)
			{
				case Pixel.MaterialType.Sand:
				{
					return Pixel.SandPixel.Update(Matrix, pos, state);
				}
				case Pixel.MaterialType.Water:
				{
					break;
				}
				case Pixel.MaterialType.Stone:
				{
					break;
				}
			}
			return pos;
		}
	}
}

namespace FallingSand.SimData {
	interface IMatrix
	{
		public Vector2I Size { get; }
	}
	
	public class StateMatrix : IMatrix
	{
		public Vector2I Size { get; }
		public Rect2I Rect { get; set; }
		private Pixel.State[,] Data { get; }
		public StateMatrix(Vector2I size)
		{
			Size = size;
			Data = new Pixel.State[size.Y, size.X];
			
			Rect = new Rect2I(Vector2I.Zero, size);
		}
		public Pixel.State this[Vector2I pos]
		{
			get => this[pos.X, pos.Y];
			set => this[pos.X, pos.Y] = value;
		}
		public Pixel.State this[int x, int y]
		{
			get => Data[y, x];
			set => Data[y, x] = value;
		}
		
		public ImageTexture AsTexture(Image image)
		{
			const int elementSize = 4; 
			
			// each rgba value uses a whole byte to store each color
			byte[] byte_array = new byte[Data.Length * elementSize];

			int i = 0;
			foreach (Pixel.State state in Data)
			{
				// fetches each of 4 color channels
				foreach (byte channel in state.Color.ToBytes())
				{
					byte_array[i++] = channel;
					
					//byte_array.SetValue(i, channel);
					//i += elementSize;
				}
			}
			image.SetData(Size.X, Size.Y, false, Image.Format.Rgba8, byte_array);

			return ImageTexture.CreateFromImage(image);
		}
			
	}
}

namespace FallingSand.Pixel
{
	public enum MaterialType : byte {Empty, Sand, Water, Stone}

	// make a custom struct so it can be passed directly as bytes to a shader
	public readonly record struct State(MaterialType Material, CompactColor Color, bool processed = false);

	public readonly record struct CompactColor(byte R8, byte G8, byte B8, byte A8 = 255)
	{
		public Color ToColor => Color.Color8(R8, G8, B8, A8);

		public static CompactColor FromColor(Color color)
		{
			return new CompactColor((byte)color.R8, (byte)color.G8, (byte)color.B8, (byte)color.A8);
		}
		
		public byte[] ToBytes()
		{
			return new byte[] { this.R8, this.G8, this.B8, this.A8 };
		}
		public static CompactColor FromBytes(byte[] bytes)
		{
			return new CompactColor(bytes[0], bytes[1], bytes[2], bytes[3]);
		}
	}

	// update pixel?
	public interface IPixel
	{
		public static Vector2I Update(StateMatrix matrix, Vector2I pos, State state)
		{
			return pos;
		}
	}
	
	public class BasePixel
	{

		public static bool IsEmpty(StateMatrix matrix, Vector2I pos)
		{
			return matrix.Rect.HasPoint(pos) && matrix[pos].Material == MaterialType.Empty;
		}

		public static void UpdatePos(StateMatrix matrix, Vector2I newPos, Vector2I oldPos, State state)
		{
			// default empty state
			matrix[oldPos] = new State(MaterialType.Empty, new CompactColor(0, 0, 0, 0));
			matrix[newPos] = state;
		}
	}

	public class SandPixel : BasePixel, IPixel
	{
		public static Vector2I Update(StateMatrix matrix, Vector2I pos, State state)
		{
			Vector2I down = pos + Vector2I.Down;
			
			// move down
			if (IsEmpty(matrix, down))
			{
				UpdatePos(matrix, down, pos, state);
				return down;
			}
			
			// move diagonals 
			foreach (Vector2I offset in new Vector2I[] { Vector2I.Left, Vector2I.Right })
			{
				Vector2I diagonal = down + offset;
				if (IsEmpty(matrix, diagonal))
				{
					UpdatePos(matrix, diagonal, pos, state);
					return diagonal;
				}
			}
			
			// stay
			return pos;
		}
	}
}