using Godot;
using System;

public partial class Note : StaticBody3D, IReadable, ICollectable // Записка. Лежит на сцене, можно прочитать а потом взять
{
	[Export(PropertyHint.MultilineText)] public string Text {get; set;}
	public bool opened {set;get;} = false; // проверка, открыта ли заметка
	[Export] public string GetTooltipText {get; set;} = "Press E to read";

	public override void _Ready () 
	{
		GetNode<Label>("CanvasLayer/Label").Text = Text;
	}

	public void Interact (Node3D Source) // Закрытие и открытие заметки при интеракции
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

	public void Read (Node ReadingObject) // Включение режима чтения при открытии
	{
		if (ReadingObject is Player player) 
		{
			player.ToggleReading(this);
		}
	}
	public void Close (Node ReadingObject) // Выключение режима чтения и добавление в инвентарь при закрытии
	{
		if (ReadingObject is Player player) 
		{
			player.ToggleReading(this);
		}
		Collect(ReadingObject);
	}
	public void Collect (Node CollectingObject) // Добавление в инвентарь
	{
		if (CollectingObject is Player player) {player.AddToInventory(this);}
		GetParent().RemoveChild(this);
	}
}
