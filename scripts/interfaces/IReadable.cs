using Godot;
using System;

public interface IReadable : IInteractable // интерфейс для объектов, которые можно прочитать
{
	[Export] string Text {get; set;} // текст читаемого объекта
	bool opened {set;get;} // открыт ли читаемый объект
	void Read (Node ReadingObject) {} // что происходит при открытии читаемого объекта. ReadingObject - объект, который читает
	void Close (Node ReadingObject) {} // что происходит при закрытии читаемого объекта. ReadingObject - объект, который читает

}

