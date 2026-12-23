using Godot;
using System;

public interface ICollectable : IInteractable // Интерфейс для объектов, которые могут быть собраны
{
	void Collect(Node CollectingObject) {} // Действие при подборе объекта. CollectingObject - тот, кто взял предмет
}
