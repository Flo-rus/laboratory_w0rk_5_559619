using Godot;
using System;

public partial class Chair : StaticBody3D, IDamagable // стул, который можно разбить
{
	[Export] public float Health { get; set; } = 10f;
	[Export] public string GetTooltipText {get; set;} // не используется

	public void ReceiveDamage (float DamageAmount) // получение урона стулом
	{
		Health -= DamageAmount;
		if (Health <= 0) 
		{
			Destroy();
		}
	}

	public void Destroy () // уничтожение стула
	{
		QueueFree();
	}

	public void Interact(Node Source) {} // не используется
}
