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
				for (int y = Matrix.Size.Y - 1; y >= 0; y--)
				//for (int y = 0; y < Matrix.Size.Y; y++)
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


