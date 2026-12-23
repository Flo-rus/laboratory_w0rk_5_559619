using Godot;
using System;

public interface IInteractable // Интерфейс для объектов, с которыми можно повзаимодействовать
{
	string GetTooltipText {get; set;} // текст подсказки взаимодействия
	void Interact(Node3D Source) {} // что происходит при взаимодействии с объектом. Source - взаимодействующий объект
}