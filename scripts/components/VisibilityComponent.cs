using Godot;
using System;
using System.Collections.Generic;
using System.Security;

[GlobalClass]
public partial class VisibilityComponent : Area3D
{
	private Node3D _CurrentTarget;
	private CharacterBody3D ParentNode;

	public override void _Ready () 
	{
		ParentNode = GetParent<CharacterBody3D>();
	}

	public Vector3 GetTarget () // Получение ближайшего объекта-цели
	{ 
		Vector3 targetPosition = new Godot.Vector3(0,0,0);
		foreach (var item in GetOverlappingBodies())
		{
			if (item != ParentNode && item is IDamagable && (!IsInstanceValid(_CurrentTarget) || item.Position.DistanceTo(ParentNode.Position) < _CurrentTarget.Position.DistanceTo(ParentNode.Position)))  
			{
				if (!(item is Player player && player.IsHiding)) // если игрок прячется, то не помечается как цель для призрака
				{
					_CurrentTarget = item;
					targetPosition = _CurrentTarget.Position;
				}
			}
		};
		if (IsInstanceValid(_CurrentTarget)) 
		{
			return _CurrentTarget.Position;
		}
		else
		{
			return targetPosition;
		}
	}

}
