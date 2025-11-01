using System;
using FallingSand.Pixel;
using FallingSand.SimData;
using Godot;

namespace FallingSand
{
	public class Util
	{
		// todo parallellise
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

		public static int RevIndex(int index, bool rev, int maxIndex = 1) => rev ? index : maxIndex - index;

		
		// cycles every four process turns so that the index will be reversed or not reversed for each (as of writing) direction sim will update through 
		public static int RevIndexByTurn(int index, Sim.ProcessTurn processTurn, int maxIndex = 1) => RevIndex(index, processTurn.ModulusFour < 2, maxIndex);
		public static Vector2I[] ShuffleTwoDir(Vector2I[] dirs)
		{
			int rand = (int)GD.Randi() % 2;
			
			Vector2I[] newdirs = new Vector2I[2];
			
			for (int i = 0; i < 2; i++)
			{
				newdirs[i] = dirs[RevIndex(i, rand == 0)];
			}
			
			return newdirs;
		}
	}
}

