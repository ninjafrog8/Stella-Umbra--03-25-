using System;
using FallingSand.SimData;
using Godot;
using Godot.Collections;

namespace FallingSand.Pixel
{
	public enum MaterialType : byte {Empty, Sand, Water, Stone}

	// make a 'custom struct'? so it can be passed directly as bytes to a shader
	public readonly record struct State(
		MaterialType Material, 
		CompactColor Color,
		Vector2 Velocity, 
		bool Processed = false,
		bool LastActive = false
	);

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
		public static readonly Vector2I[] Sides = new Vector2I[] { Vector2I.Left, Vector2I.Right}; 
		public static readonly Vector2 Gravity = Vector2.Down / FallingSand.DisplaySize; 

		public static bool IsAvailable(StateMatrix matrix, Vector2I pos) => PosInMatrix(matrix, pos) && IsEmptyUnsafe(matrix, pos);

		public static bool IsEmptyUnsafe(StateMatrix matrix, Vector2I pos) => matrix[pos].Material == MaterialType.Empty;

		public static bool PosInMatrix(StateMatrix matrix, Vector2I pos) => matrix.Rect.HasPoint(pos);

		public static Vector2I TestMoveAndCollide(StateMatrix matrix, Vector2I pos, Vector2I newPos)
		{
			if (pos == newPos)
			{
				return pos;
			}
			
			Array<Vector2I> path = Geometry2D.BresenhamLine(pos, newPos);

			int i = 0;
			foreach (Vector2I point in path)
			{
				if (point != path[0])
				{
					if (!IsAvailable(matrix, point))
					{
						return path[i];
					}

					i++;
				}
			}

			return newPos;
		}

		public static void UpdatePos(StateMatrix matrix, Vector2I newPos, Vector2I oldPos, State state)
		{

			bool active = newPos != oldPos;
			
			if (active)
			{
				// default empty state?
				matrix[oldPos] = new State(MaterialType.Empty, new CompactColor(0, 0, 0, 0), Vector2.Zero);
			}

			matrix[newPos] = state with {Processed = true, LastActive = active};
		}
	}

	public class SandPixel : BasePixel, IPixel
	{
		public static Vector2I Update(StateMatrix matrix, Vector2I pos, State state)
		{
			Vector2 MaxVelocity = Gravity * 5;
			
			Vector2 newVelocity = (state.Velocity + Gravity).Max(MaxVelocity);
			state = state with { Velocity = newVelocity };
			
			Vector2I applyVelocity = pos + (Vector2I)(newVelocity.Round());
			
			Vector2I down = pos + Vector2I.Down;
			
			// move down
			Vector2I newPos = TestMoveAndCollide(matrix, pos, applyVelocity);
			//Vector2I newPos = down;
			
			if (newPos != pos)
			//if (IsAvailable(matrix, newPos))
			{
				UpdatePos(matrix, newPos, pos, state);
				return newPos;
			} 
			state = state with { Velocity = Vector2.Zero }; // collision so reset gravity
			
			//if (PosInMatrix(matrix, down) && matrix[down].LastActive == false) // avoid moving diagonals when piece below is also falling
			
			// move diagonals 
			foreach (Vector2I offset in Util.ShuffleTwoDir(Sides))
			{
				Vector2I diagonal = down + offset;
				if (IsAvailable(matrix, diagonal))
				{
					UpdatePos(matrix, diagonal, pos, state);
					return diagonal;
				}
			}
			
			// stay
			UpdatePos(matrix, pos, pos, state);
			return pos;
		}
	}

	public class WaterPixel : BasePixel, IPixel
	{
		public static Vector2I Update(StateMatrix matrix, Vector2I pos, State state)
		{
			// move down/diagonals
			Vector2I newPos = SandPixel.Update(matrix, pos, state);
			
			// could not move down/diagonals
			if (newPos == pos)
			{
				// flow
				
				//uint rand = GD.Randi() % 2; // 0 or 1
				//for (int i = 0; i < 2; i++) // 0 and 1 inc
				//{
				//	Vector2I offset = Sides[Util.RandIndex(i, (int)rand)];
					
				foreach (Vector2I offset in Util.ShuffleTwoDir(Sides))
				{
					Vector2I side = pos + offset;
					if (IsAvailable(matrix, side))
					{
						UpdatePos(matrix, side, pos, state);
						return side;
					}
				}
				
				// no available spaces
				return pos;
			}
			
			// successfully move down/diagonals (no need to set state)
			return newPos;
		}
	}

	public class StonePixel : BasePixel {}
}