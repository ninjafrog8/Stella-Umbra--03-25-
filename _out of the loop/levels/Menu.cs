using Godot;
using System;

public partial class Menu : CanvasLayer
{
	bool isPaused = false;
	Sprite2D pauseSprite;
	
	public override void _Ready()
	{
		pauseSprite = GetNode<Sprite2D>("Pause");
	}
	
	/// <summary>
	/// should check if not externally paused, to avoid override
	/// </summary>
	public void Pause()
	{
		isPaused = !isPaused;
		pauseSprite.Visible = isPaused;
		GetTree().Paused = isPaused;
	}
	public override void _Process(double delta)
	{
		

		if (Input.IsActionJustPressed("escape") && GetTree().Paused == isPaused)
		{
			Pause();
		}
	}

}
