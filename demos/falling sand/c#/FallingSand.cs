using System;
using FallingSand.Pixel;
using FallingSand.SimData;
using Godot;

namespace FallingSand
{
	public partial class FallingSand : Node2D
	{
		private Sim Sim;
		public const float DisplaySize = 2;
		
		// sprite texture must be UN centered
		private Sprite2D Sprite;

		private DrawPixels Draw;
		
		private Image Image = new Image();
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
			
			Sprite.Texture = Sim.Matrix.AsTexture(Image);
		}

		private class DrawPixels
		{
			private FallingSand Parent;
			private Vector2I? LastPos;  
			public Pixel.MaterialType Material = Pixel.MaterialType.Sand;
			public int BrushRadius = 3;
			
			public DrawPixels(FallingSand parent)
			{
				Parent = parent;
			}
			public void DrawWithMouse()
			{
				if (Input.IsActionJustPressed("right_click"))
				{
					Material = Material == Pixel.MaterialType.Sand ? Pixel.MaterialType.Water : Pixel.MaterialType.Sand;
				}
				
				Vector2I? pos = GetMousePos();

				if (pos.HasValue && LastPos.HasValue && Input.IsActionPressed("left_click"))
				{
					foreach (Vector2I point in Geometry2D.BresenhamLine(pos.Value, LastPos.Value))
					{
						Pixel.State newState;
						if (Material == Pixel.MaterialType.Sand)
						{
							newState = new Pixel.State(Pixel.MaterialType.Sand, new CompactColor(244, 164, 96, 255), Vector2.Zero);
						}
						else
						{
							newState = new Pixel.State(Pixel.MaterialType.Water, new CompactColor(0, 0, 255), Vector2.Zero);
						}
						
						
						
						// set values in brush radius to material
						Rect2I circleRect = new Rect2I(point - (Vector2I.One * BrushRadius), Vector2I.One * ((BrushRadius * 2) + 1));
						Util.IteratePos(
							rect: circleRect,
							function: (Vector2I circlePoint) =>
							{
								if (Geometry2D.IsPointInCircle(circlePoint, point, BrushRadius))
								{
									
									Parent.Sim.Matrix[circlePoint] = newState;
								}
							}
						);
						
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
		public record struct ProcessTurn(bool IsEven, int ModulusFour = 0);
		public StateMatrix Matrix { get; }
		private ProcessTurn processTurn = new ProcessTurn(false);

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
			
			// reset process 
			Matrix.Modify((Vector2I pos, Pixel.State state) => state with { Processed = false, });
			processTurn.IsEven = !processTurn.IsEven;
			
			Matrix.ForEach(
				function: (Vector2I pos, Pixel.State state) =>
				{
					
					if (state.Processed == false)
					{
						UpdatePixel(pos, state);

					}
				},
				revX: processTurn.IsEven, // alternate between left/right
				revY: true
			);
				
		}

		private Vector2I UpdatePixel(Vector2I pos, Pixel.State state)
		{
			switch (state.Material)
			{
				case Pixel.MaterialType.Sand:
				{
					return Pixel.SandPixel.Update(Matrix, pos, state, processTurn); // todo Pass ProcessTurn record in, so randomisation is not needed for every single pixel
				}// todo solid pixels
				case Pixel.MaterialType.Water:
				{
					return Pixel.WaterPixel.Update(Matrix, pos, state, processTurn);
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