using Godot;
using System;

public partial class Door : CharacterBody3D, IInteractable// дверь, которую можно открыть и закрыть
{
	[Export] public float Health { get; set; } = 50f;
	public bool opened = false; // проверка, открыта ли дверь
	[Export] private Node RootNode; 
	[Export] public string GetTooltipText {get; set;} = "Press E to open";

	public void Interact(Node3D Source) // открытие и закрытие двери
	{	
		if (opened) 
		{
			RootNode.GetNode<AnimationPlayer>("AnimationPlayer").Play("Close");
			GetTooltipText = "Press E to open";
		}
		else 
		{
			RootNode.GetNode<AnimationPlayer>("AnimationPlayer").Play("Open");
			GetTooltipText = "Press E to close";
		}
		opened = !opened;
	}
}
