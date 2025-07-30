using System;
using System.Collections.Generic;
using System.Linq;
using FallingSand.SimData;
using Godot;

namespace FallingSand.Pixel
{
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

		public CompactColor Vary(float maxVariation)
		{
			return FromBytes(ToBytes().Select(
				(_byte, i) =>
				{
					if (i == 3) return _byte; // alpha is fixed
					float vary = (GD.Randf() * maxVariation) - (0.5f * maxVariation);
					float newVal = _byte + (_byte * vary);
					return (byte)Math.Clamp(newVal, 0f, 255f);
				}).ToArray()
			);
		}
	}
	// todo maybe refactor this and move inside either material or state classes, for more organisation
	public static class Properties
	{
		public static readonly Dictionary<MaterialType, MaterialProperty> MaterialProperties = new Dictionary<MaterialType, MaterialProperty>
		{
			{ MaterialType.Empty , new MaterialProperty(
						Color: new CompactColor(0, 0, 0, 0),
						Density : 0.0f
					)},
			{ MaterialType.Sand , new MaterialProperty(
						Color: new CompactColor(244, 164, 96, 255), 
						Density : 0.5f
				)},
			{ MaterialType.Water , new MaterialProperty(
						Color: new CompactColor(0, 0, 255),
						Density : 0.1f
			)},
			{ MaterialType.Stone , new MaterialProperty(
						Color: new CompactColor(128, 128, 128),
						Density : 5.0f
			)}
		};

		public readonly record struct MaterialProperty(CompactColor Color, float Density);
	}
	
	public enum MaterialType : byte
	{
		Empty,
		Sand,
		Water,
		Stone
	}

	// todo maybe readonly is taking up data by needing to be rewritten???
	public readonly record struct State(
		MaterialType Material,
		CompactColor Color,
		Vector2 Velocity,
		bool Processed = false,
		bool LastActive = false
	)
	{
		public static State NewState(MaterialType material)
		{
			return new State(
				material, 
				Properties.MaterialProperties[material].Color.Vary(0.1f),
				Vector2.Zero
			);
		}
		
		public static State EmptyState() => NewState(MaterialType.Empty);
		
		public Properties.MaterialProperty GetProperties => Properties.MaterialProperties[Material];
	}

}