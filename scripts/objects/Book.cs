using Godot;
using System;

public partial class Book : StaticBody3D, IReadable // книга, лежит на сцене и можно прочитать
{
	[Export(PropertyHint.MultilineText)] public string Text {get; set;}
	public bool opened {set;get;} = false; // открыта ли книга
	[Export] public string GetTooltipText {get; set;} = "Press E to read";

	public override void _Ready () 
	{
		GetNode<Label>("CanvasLayer/Label").Text = Text;
	}

	public void Interact (Node3D Source) // открытие и закрытие книги при взаимодействии
	{
		if (opened) 
		{
			Close(Source);
		}
		else 
		{
			Read(Source);
		}
		opened = !opened;
	}

	public void Read (Node ReadingObject) // включение режима чтения при открытии
	{
		if (ReadingObject is Player player) 
		{
			player.ToggleReading(this);
		}
	}
	public void Close (Node ReadingObject) // выключение режима чтения при закрытии
	{
		if (ReadingObject is Player player) 
		{
			player.ToggleReading(this);
		}
	}
}
