using System;
using FallingSand.SimData;
using Godot;
using Godot.Collections;

namespace FallingSand.Pixel.Types
{
	// todo particle class
	public class SandPixel : BasePixel, IPixel
	{
		public static Vector2I Update(StateMatrix matrix, Vector2I pos, State state, Sim.ProcessTurn processTurn)
		{
			// todo tweak velocity settings
			Vector2 maxVelocity = Vector2.Down * DisplayUnit * 15;
			
			Vector2 newVelocity = (state.Velocity + Gravity).Min(maxVelocity);
			state = state with { Velocity = newVelocity };
			
			Vector2I appliedVelocity = pos + (Vector2I)(newVelocity.Round());
			
			Vector2I down = pos + Vector2I.Down;
			
			// move down
			Vector2I newPos = TestMoveAndCollide(matrix, pos, appliedVelocity, state);
			if (newPos != pos)
			{
				// todo 
				// 1. densitiy property ~~
				// 2. updatepos / isempty should allow for displacing objects with lower density ~~
				// 3. resistance affects terminal velocity & acceleration
				
				MoveTo(matrix, newPos, pos, state);
				return newPos;
			} 
			
			// move diagonals 
			if (IsDisplacableTo(matrix, down, state) == false)
			{
				// todo maybe add random lateral velocity (based on material weight)
				// this would also need friction to be implemented earlier
				state = state with { Velocity = Vector2.Zero }; // collision so reset gravity
				for (int i = 0; i < 2; i++) // 0 and 1 inc
				{

					// todo this needs to be random/alternate BY PIXEL to further minimise weird diagonal lines behaviour (see corresponding water statement)
					Vector2I offset = Sides[Util.RevIndexByTurn(i, processTurn)];

					Vector2I diagonal = down + offset;
					if (IsDisplacableTo(matrix, diagonal, state))
					{
						MoveTo(matrix, diagonal, pos, state);
						return diagonal;
					}
				}
			}
			
			// stay
			MoveToEmpty(matrix, pos, pos, state);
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
				// todo increase flow size (based on pixel property or custom material data)
				for (int i = 0; i < 2; i++) // 0 and 1 inc
				{
					Vector2I offset = Sides[Util.RevIndexByTurn(i, processTurn)];
					// todo try: Vector2I offset = Sides[Util.RevIndex(i, pos.X % 2 == 0)]; 
					// maybe smt like (pos.X % 2 == 0) == processTurn.isEven so that it alternates??
					
					Vector2I side = pos + offset;
					if (IsAvailable(matrix, side))
					{
						MoveToEmpty(matrix, side, pos, state);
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