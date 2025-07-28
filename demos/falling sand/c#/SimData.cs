using System;
using FallingSand.Pixel;
using Godot;

namespace FallingSand.SimData {
	interface IMatrix
	{
		public Vector2I Size { get; }
	}
	
	public class StateMatrix : IMatrix
	{
		public Vector2I Size { get; }
		public Rect2I Rect { get; set; }
		private Pixel.State[,] Data { get; }
		public StateMatrix(Vector2I size)
		{
			Size = size;
			Data = new Pixel.State[size.Y, size.X];
			
			Rect = new Rect2I(Vector2I.Zero, size);
		}
		public Pixel.State this[Vector2I pos]
		{
			get => this[pos.X, pos.Y];
			set => this[pos.X, pos.Y] = value;
		}
		public Pixel.State this[int x, int y]
		{
			get => Data[y, x];
			set => Data[y, x] = value;
		}
		
		public ImageTexture AsTexture(Image image)
		{
			const int elementSize = 4; 
			
			// each rgba value uses a whole byte to store each color
			byte[] byte_array = new byte[Data.Length * elementSize];

			int i = 0;
			foreach (Pixel.State state in Data)
			{
				// fetches each of 4 color channels
				foreach (byte channel in state.Color.ToBytes())
				{
					byte_array[i++] = channel;
					
					//byte_array.SetValue(i, channel);
					//i += elementSize;
				}
			}
			image.SetData(Size.X, Size.Y, false, Image.Format.Rgba8, byte_array);

			return ImageTexture.CreateFromImage(image);
		}
			
	}
}