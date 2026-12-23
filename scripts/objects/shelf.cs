using Godot;
using System;

public partial class shelf : StaticBody3D, IHideable // Для шкафа и кровати одинаковые скрипты
{
	[Export] public string GetTooltipText {get; set;} = "Press E to hide";
	[Export] public Marker3D QuitPosition {get; set;}
	[Export] public Marker3D InsidePosition {get; set;}
	public bool IsHiding {get; set;} = false;

	public void Interact(Node3D Source) // вход и выход из шкафа или кровати
	{
		if (!IsHiding)
		{
			Enter(Source);
			GetTooltipText = "Press E to quit";
		}
		else
		{
			Quit(Source);
			GetTooltipText = "Press E to hide";
		}
		IsHiding = !IsHiding;
	}

	public void Enter (Node3D Source) // игрок прячется
	{
		Source.Position = InsidePosition.GlobalPosition;
		Source.Rotation = InsidePosition.GlobalRotation;
		if (Source is Player player)
		{
			player.IsHiding = true;
		}
	}

	public void Quit (Node3D Source) // игрок выходит из объекта
	{
		Source.Position = QuitPosition.GlobalPosition;
		Source.Rotation = QuitPosition.GlobalRotation;
	}
}
