using System;
using FallingSand.SimData;
using Godot;
using Godot.Collections;

namespace FallingSand.Pixel
{
	public interface IPixel
	{
		// todo dependancy injection on sim?? 
		public static Vector2I Update(StateMatrix matrix, Vector2I pos, State state, Sim.ProcessTurn processTurn)
		{
			return pos;
		}
	}

	public class BasePixel
	{
		public static readonly Vector2I[] Sides = new Vector2I[] { Vector2I.Left, Vector2I.Right };
		public static readonly Vector2 DisplayUnit = Vector2.One / FallingSand.DisplaySize;
		public static readonly Vector2 Gravity = Vector2.Down * DisplayUnit;

		public static bool IsAvailable(StateMatrix matrix, Vector2I pos) =>
			PosInMatrix(matrix, pos) && IsEmptyUnsafe(matrix, pos);

		public static bool IsEmptyUnsafe(StateMatrix matrix, Vector2I pos) =>
			matrix[pos].Material == MaterialType.Empty;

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
				// todo use default empty state?
				matrix[oldPos] = new State(MaterialType.Empty, new CompactColor(0, 0, 0, 0), Vector2.Zero);
			}

			matrix[newPos] = state with { Processed = true, LastActive = active };
		}
	}
}