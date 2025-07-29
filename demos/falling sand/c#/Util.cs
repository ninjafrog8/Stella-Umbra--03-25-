using System;
using FallingSand.Pixel;
using FallingSand.SimData;
using Godot;

namespace FallingSand
{
	public class Util
	{
		// parallel variant
		public static void IteratePos(Rect2I rect, Action<Vector2I> function, bool revX = false, bool revY = false)
		{
			for (int x = 0; x < rect.Size.X; x++)
			{
				for (int y = 0; y < rect.Size.Y; y++)
				{
					// reverse if needed
					int px = revX ? rect.Size.X - (x + 1) : x;
					int py = revY ? rect.Size.Y - (y + 1) : y;
					
					Vector2I pos = new Vector2I(px, py);
					function(rect.Position + pos);
				}
			}
		}

		public static int RandIndex(int index, int rand) => rand == 0 ? index : 1 - index;

		public static Vector2I[] ShuffleTwoDir(Vector2I[] dirs)
		{
			int rand = (int)GD.Randi() % 2;
			
			Vector2I[] newdirs = new Vector2I[2];
			
			for (int i = 0; i < 2; i++)
			{
				newdirs[i] = dirs[RandIndex(i, rand)];
			}
			
			return newdirs;
		}
	}
}

