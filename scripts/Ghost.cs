using Godot;
using System;

public partial class Ghost : CharacterBody3D, IDamagable // призрак, который может ходить по маркерам, гнаться за игроком если заметит его, ломать табуретки. его можно ударить, будет замедлен
{
	[Export] public Godot.Collections.Array<Marker3D> WayPoints; // маркеры, по которым может ходить
	[Export] public MoveComponent moveComponent; 
	public float Health { get; set; } = 100; 
	[Export] public float DamageAmount; // количество урона
	public String GetTooltipText { get; set; } // не используется

	public override void _Ready ()
	{
		moveComponent.WayPoints = WayPoints;
	}
	
	public void ReceiveDamage (float DamageAmount) // замедление при ударе
	{
		moveComponent.MoveSpeed = 50;
	}

	
	public void OnDamageTimeout () // удар призрака по объекту
	{
		foreach (Node3D item in GetNode<Area3D>("DamageArea").GetOverlappingBodies())
		{
			if (item is IDamagable damagable && item != this)
			{
				damagable.ReceiveDamage(DamageAmount);
			}
		}
	}

	public void Destroy () {} // не используется
	public void Interact (Node3D source) {} // не используется
}
