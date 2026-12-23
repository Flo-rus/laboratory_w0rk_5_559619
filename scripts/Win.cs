using Godot;
using System;

public partial class Win : Control // Скрипт экрана победы и поражения
{

	public override void _Ready ()
	{
		Input.MouseMode = Input.MouseModeEnum.Visible;
	}
	public void Restart () 
	{
		GetTree().ChangeSceneToFile("res://scenes/scene.tscn");
	}

	public void Quit ()
	{
		GetTree().Quit();
	}
}
