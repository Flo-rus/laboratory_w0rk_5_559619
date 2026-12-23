using Godot;
using System;

public interface IHideable : IInteractable // интерфейс объекта в котором можно спрятаться
{
	Marker3D QuitPosition {get; set;} // позиция, где оказывается игрок, когда выйдет оттуда, где прятался
	Marker3D InsidePosition {get; set;} // позиция, где оказывается игрок, когда спрятался в чем-то
	bool IsHiding {get; set;} // проверка, прячется ли
	public void Enter(Node3D Source) {} // вход в объект, в котором можно спрятаться
	public void Quit(Node3D Source) {} // выход из объекта, в котором можно спрятаться
}
