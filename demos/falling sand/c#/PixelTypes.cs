using System;
using FallingSand.SimData;
using Godot;
using Godot.Collections;

namespace FallingSand.Pixel.Types
{
	public class SandPixel : BasePixel, IPixel
	{
		public static Vector2I Update(StateMatrix matrix, Vector2I pos, State state, Sim.ProcessTurn processTurn)
		{
			Vector2 maxVelocity = Vector2.Down * DisplayUnit * 15;
			
			Vector2 newVelocity = (state.Velocity + Gravity).Min(maxVelocity);
			state = state with { Velocity = newVelocity };
			
			Vector2I appliedVelocity = pos + (Vector2I)(newVelocity.Round());
			
			Vector2I down = pos + Vector2I.Down;
			
			// move down
			Vector2I newPos = TestMoveAndCollide(matrix, pos, appliedVelocity);
			if (newPos != pos)
			{
				UpdatePos(matrix, newPos, pos, state);
				return newPos;
			} 
			
			// move diagonals 
			if (IsAvailable(matrix, down) == false)
			{
				state = state with { Velocity = Vector2.Zero }; // collision so reset gravity
				for (int i = 0; i < 2; i++) // 0 and 1 inc
				{

					// todo this needs to be random/alternate by pixel to further minimise weird diagonal lines behaviour
					Vector2I offset = Sides[Util.RevIndexByTurn(i, processTurn)];

					Vector2I diagonal = down + offset;
					if (IsAvailable(matrix, diagonal))
					{
						UpdatePos(matrix, diagonal, pos, state);
						return diagonal;
					}
				}
			}
			
			// stay
			UpdatePos(matrix, pos, pos, state);
			return pos;
		}
	}

	public class WaterPixel : BasePixel, IPixel
	{
		public static Vector2I Update(StateMatrix matrix, Vector2I pos, State state, Sim.ProcessTurn processTurn)
		{
			// try to move down or in diagonals
			Vector2I newPos = SandPixel.Update(matrix, pos, state, processTurn);
			
			// could not move down or in diagonals
			if (newPos == pos && !IsAvailable(matrix, pos + Vector2I.Down)) 
			{
				for (int i = 0; i < 2; i++) // 0 and 1 inc
				{
					Vector2I offset = Sides[Util.RevIndexByTurn(i, processTurn)];
					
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