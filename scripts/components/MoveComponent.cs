using Godot;
using System;

[GlobalClass]
public partial class MoveComponent : Node // компонент движения
{
	
	private Vector3 target; 
	private CharacterBody3D ParentNode; 
	[Export] public VisibilityComponent TargetSource; // VisibilityComponent, который назвначает цель
	public double MoveSpeed = 150;
	[Export] public double MaxMoveSpeed = 150;
	[Export] private double AttackDistance = 10;
	[Export] public RayCast3D raycast;
	public Marker3D CurrentWayPoint; // текущий маркер
	public Godot.Collections.Array<Marker3D> WayPoints; // массив маркеров, к которым призрак может пойти

	public override void _Ready()
	{
		ParentNode = GetParent<CharacterBody3D>();
		MoveSpeed = MaxMoveSpeed;
	}

	public override void _Process(double delta)
	{
		if (TargetSource != null) // получение цели и направление рейкаста в ее сторону
		{ 
			target = TargetSource.GetTarget();
			raycast.LookAt(target);
			raycast.RotationDegrees += new Godot.Vector3(0, 90, -90);
		}
		
		if (target != new Vector3(0,0,0) && raycast.GetCollider() is IDamagable) // движение, если до цели можно добраться
		{ 
			Move(delta);
		}
		else
		{
			if (IsInstanceValid(CurrentWayPoint) && ParentNode.Position.DistanceTo(CurrentWayPoint.Position) > 0.1) // замена цели на маркер
			{
				target = CurrentWayPoint.Position;
				Move(delta);
			}
			else 
			{
				CurrentWayPoint = WayPoints.PickRandom(); // если призрак дошел до маркера, то получает новый маркер

			}
		}
		MoveSpeed = (float)Math.Clamp(MoveSpeed+0.2, -100, MaxMoveSpeed); // постепенное увеличение скорости призрака до максимальной, если игрок его ударил

	}
	public void Move (double delta) // движение в сторону цели
	{
		if (target.DistanceTo(ParentNode.Position) > AttackDistance) 
		{
			ParentNode.Velocity = (target - ParentNode.Position).Normalized()*(float)MoveSpeed*(float)delta;
		}
		else 
		{
			ParentNode.Velocity = new Vector3(0,0,0);
		}
		ParentNode.MoveAndSlide();
	}

}
