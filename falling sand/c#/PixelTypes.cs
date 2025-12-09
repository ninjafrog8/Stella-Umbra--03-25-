using System;
using FallingSand.SimData;
using Godot;
using Godot.Collections;

namespace FallingSand.Pixel
{
	public partial class Behaviour
	{

		// todo make instance so data can be provided
		// todo particle class
		public class Sand
		{
			public static Vector2I Update(UpdateContext c, Behaviour p)
			{
				// todo tweak velocity settings
				Vector2 maxVelocity = Vector2.Down * Behaviour.DisplayUnit * 15;

				Vector2 newVelocity = (c.State.Velocity + Behaviour.Gravity).Min(maxVelocity);
				c.State = c.State with { Velocity = newVelocity };

				Vector2I appliedVelocity = c.Pos + (Vector2I)(newVelocity.Round());

				Vector2I down = c.Pos + Vector2I.Down;

				// move down
				Vector2I newPos = p.TestMoveAndCollide(c.Matrix, c.Pos, appliedVelocity, c.State);
				if (newPos != c.Pos)
				{
					// todo 
					// 1. densitiy property ~~
					// 2. updatepos / isempty should allow for displacing objects with lower density ~~
					// 3. resistance affects terminal velocity & acceleration

					p.MoveTo(c.Matrix, newPos, c.Pos, c.State);
					return newPos;
				}

				// move diagonals 
				if (p.IsDisplacableTo(c.Matrix, down, c.State) == false)
				{
					// todo maybe add random lateral velocity (based on material weight)
					// this would also need friction to be implemented earlier
					
					// todo collision with another moving object should not count
					c.State = c.State with { Velocity = Vector2.Zero }; // collision so reset gravity
					
					for (int i = 0; i < 2; i++) // 0 and 1 inc
					{

						// todo this needs to be random/alternate BY PIXEL to further minimise weird diagonal lines behaviour (see corresponding water statement)
						//Vector2I offset = Sides[Util.RevIndexByTurn(i, processTurn)];
						Vector2I offset = Behaviour.Sides[Util.RevIndex(i, (c.Pos.X % 2 == 0))];

						Vector2I diagonal = down + offset;
						if (p.IsDisplacableTo(c.Matrix, diagonal, c.State))
						{
							p.MoveTo(c.Matrix, diagonal, c.Pos, c.State);
							return diagonal;
						}
					}
				}

				// stay
				p.MoveToEmpty(c.Matrix, c.Pos, c.Pos, c.State);
				return c.Pos;
			}
		}

		public class Water
		{
			public static Vector2I Update(UpdateContext c, Behaviour p)
			{
				// try to move down or in diagonals
				Vector2I newPos = Sand.Update(c, p);

				// could not move down or in diagonals
				if (newPos == c.Pos && !p.IsAvailable(c.Matrix, c.Pos + Vector2I.Down))
				{
					// todo increase flow size (based on pixel property or custom material data)
					for (int i = 0; i < 2; i++) // 0 and 1 inc
					{
						//Vector2I offset = Sides[Util.RevIndexByTurn(i, processTurn)];
						Vector2I offset = Behaviour.Sides[Util.RevIndex(i, (c.Pos.X % 2 == 0))];
						// todo try: Vector2I offset = Sides[Util.RevIndex(i, pos.X % 2 == 0)]; 
						// maybe smt like (pos.X % 2 == 0) == processTurn.isEven so that it alternates??

						Vector2I side = c.Pos + offset;
						if (p.IsAvailable(c.Matrix, side))
						{
							p.MoveToEmpty(c.Matrix, side, c.Pos, c.State);
							return side;
						}
					}

					// no available spaces
					return newPos;
				}

				// successfully move down/diagonals (no need to set state)
				return newPos;
			}
		}

		public class Stone {}
	}
}