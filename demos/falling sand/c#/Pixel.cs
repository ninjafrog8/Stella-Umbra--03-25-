using System;
using FallingSand.SimData;
using Godot;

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