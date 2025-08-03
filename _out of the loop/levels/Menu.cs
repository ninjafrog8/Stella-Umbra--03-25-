using Godot;
using System;
using System.Collections.Generic;

public record struct KeyTip(Control Node, bool available, PropertyTweener Tween = null);

public partial class Menu : CanvasLayer
{
	public static Menu INS;

	public Dictionary<string, KeyTip> Keys = new Dictionary<string, KeyTip>();
	
	bool isPaused = false;
	private bool init = false;
	Sprite2D pauseSprite;
	
	public override void _Ready()
	{
		pauseSprite = GetNode<Sprite2D>("Pause");
		INS = this;
		
		HBoxContainer Container = GetNode<HBoxContainer>("Container");
		
		foreach (Node c in Container.GetChildren())
		{
			Control control = c as Control;
			{
				string s = control.Name;
				Keys.Add(s, new KeyTip(control, true));
			}
		}
		
		init = true;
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

	public void SetKeyAvailability(string name, bool available)
	{
		if (init == false) return;
		
		KeyTip c = Keys[name.ToUpper()];
		
		if (c.available != available)
		{
			Color targetColor = available ? Colors.White : new(1, 1, 1, 0.5f);
			
			/*if (c.Tween != null) c.Tween

			else*/
			{
				c.Tween = GetTree().CreateTween()
					.TweenProperty(c.Node, "modulate", targetColor, 0.5f)
					.SetTrans(Tween.TransitionType.Sine)
					.SetEase(Tween.EaseType.Out);
			}
			
			c.available = available;
		}
		
	}
}
