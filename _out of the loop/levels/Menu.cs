using Godot;
using System;
using System.Collections.Generic;

public record struct KeyTip(Control Node, bool available, Tween Tween = null);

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

		if (GetTree().Paused == false)
		{
			if (Input.IsActionPressed("reload") && Input.IsActionJustPressed("enter"))
			{
				GetTree().ReloadCurrentScene();
				
				/*
				var tree = GetTree();
				var currentScene = tree.CurrentScene;
				var scenePath = currentScene.SceneFilePath;

				// Load fresh PackedScene
				var packedScene = ResourceLoader.Load<PackedScene>(scenePath);
				var newScene = packedScene.Instantiate();

				// Remove old scene
				currentScene.QueueFree();

				// Add new scene after a frame to ensure cleanup
				tree.ProcessFrame += () => {
					tree.Root.AddChild(newScene);
					tree.CurrentScene = newScene;
				};*/


			}
		}
	}

	public void SetKeyAvailability(string name, bool available)
	{
		if (init == false) return;
		
		KeyTip c = Keys[name.ToUpper()];
		
		if (c.available != available)
		{
			Color targetColor = available ? Colors.White : new(1, 1, 1, 0.5f);
			
			if (c.Tween != null)
			{
				c.Tween.Kill();
			};
			
			c.Tween = GetTree().CreateTween();

			c.Tween
				.SetParallel(true);

			c.Tween
				.TweenProperty(c.Node, "modulate", targetColor, 0.2f)
				.SetTrans(Tween.TransitionType.Cubic)
				.SetEase(Tween.EaseType.Out);
			
			/*
			c.Tween
				.TweenProperty(c.Node, "modulate", targetColor, 0.2f)
				.SetTrans(Tween.TransitionType.Cubic)
				.SetEase(Tween.EaseType.Out);*/
			
			Keys[name] = c with {available = available, Tween = c.Tween};
		}
		
	}
}
