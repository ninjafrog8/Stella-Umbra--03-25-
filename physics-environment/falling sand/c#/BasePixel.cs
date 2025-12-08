using System;
using FallingSand.SimData;
using Godot;
using Godot.Collections;

namespace FallingSand.Pixel
{
	public class UpdateContext
	{
		public readonly Sim Sim;
		public readonly StateMatrix Matrix;

		public Vector2I Pos;
		public State State;

		public UpdateContext(Sim sim)
		{
			Sim = sim;
			Matrix = sim.Matrix;
		}

		public void Process(Vector2I pos, State state)
		{
			Pos = pos;
			State = state;

			Dispatch();
		}

		private void Dispatch()
		{
			Sim.ProcessTurn processTurn = Sim.processTurn;

			switch (State.Material)
			{
				case Pixel.MaterialType.Sand:
				{
					Pixel.Behaviour.Sand.Update(this, Behaviour.Instance);
					return;
				}
				case Pixel.MaterialType.Water:
				{
					Pixel.Behaviour.Water.Update(this, Behaviour.Instance);
					return;
				}
				case Pixel.MaterialType.Stone:
				{
					return;
				}
			}
		}
	}


	public partial class Behaviour
	{
		public static readonly Vector2I[] Sides = new Vector2I[] { Vector2I.Left, Vector2I.Right };
		public static readonly Vector2 DisplayUnit = Vector2.One / FallingSand.DisplaySize;
		public static readonly Vector2 Gravity = Vector2.Down * DisplayUnit * 1.0f;

		public static readonly Behaviour Instance = new Behaviour();

		public bool IsAvailable(StateMatrix matrix, Vector2I pos) =>
			PosInMatrix(matrix, pos) && IsEmptyUnsafe(matrix, pos);

		public bool IsEmptyUnsafe(StateMatrix matrix, Vector2I pos) =>
			matrix[pos].Material == MaterialType.Empty;

		public bool IsDisplacableTo(StateMatrix matrix, Vector2I pos, Pixel.State self) =>
			PosInMatrix(matrix, pos) && matrix[pos].GetProperties.Density < self.GetProperties.Density;

		public bool PosInMatrix(StateMatrix matrix, Vector2I pos) => matrix.Rect.HasPoint(pos);

		// moves the pixel between two positions, returns the last position it can move to
		// todo custom record return type
		public Vector2I TestMoveAndCollide(StateMatrix matrix, Vector2I pos, Vector2I newPos, Pixel.State self)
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
					if (!IsDisplacableTo(matrix, point, self))
					{
						return path[i];
					}

					i++;
				}
			}

			return newPos;
		}

		public void SwapPos(StateMatrix matrix, Vector2I fromPos, Vector2I toPos, State fromState, State toState)
		{
			bool active = fromPos != toPos;

			if (active)
			{
				matrix[fromPos] = toState;
			}

			matrix[toPos] = fromState with { Processed = true, LastActive = active };
		}

		// todo displace func, calls displace on pixel which moves it into nearest square
		// uses collider to start velocity? 
		// affects velocity based on density difference

		public void MoveTo(StateMatrix matrix, Vector2I newPos, Vector2I oldPos, State state) =>
			SwapPos(matrix, oldPos, newPos, state, matrix[newPos]
			);

		public void MoveToEmpty(StateMatrix matrix, Vector2I newPos, Vector2I oldPos, State state)
		{

			SwapPos(matrix, oldPos, newPos, state, State.EmptyState());
		}
	}
}