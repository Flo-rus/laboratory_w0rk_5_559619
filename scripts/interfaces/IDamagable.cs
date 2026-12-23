using Godot;
using System;

public interface IDamagable : IInteractable // интерфейс для объектов, которые могут получать урон и быть уничтожены
{
	float Health {get; set; } // количество очков жизни у объекта
	void ReceiveDamage (float DamageAmount) {} // метод получения урона объектом
	void Destroy () {} // метод уничтожения объекта
	
}
