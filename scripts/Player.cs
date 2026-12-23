using Godot;
using System;

[GlobalClass]
public partial class Player : CharacterBody3D, IDamagable
{
    [Export] private float PlayerSpeed = 5.0f; // Скорость
    [Export] private float MouseSensitivity = 0.002f; // чувствительность мыши
    [Export] public Godot.Collections.Array<Node> Inventory = new Godot.Collections.Array<Node>(); // массив инвентаря
    [Export] public float Damage = 5f; // Урон игрока
    private IInteractable ObjectInHands; // Объект, на который смотрит игрок
    public bool IsHiding = false; // Проверка на то, прячется ли сейчас игрок
    public float Health {get; set;} // не используется
    public string GetTooltipText {get; set;} // не используется

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
        GetNode<Button>("CanvasLayer/ReadMenu/close").Pressed += CloseReadable;
    }

    public override void _PhysicsProcess(double delta) // движение
    {
        Vector3 velocity = Velocity;
        Vector2 input = Input.GetVector("left", "right", "forward", "backward");
        Vector3 MoveDirection = Transform.Basis * new Vector3(input.X, 0, input.Y);
        velocity.X = MoveDirection.X * PlayerSpeed;
        velocity.Z = MoveDirection.Z * PlayerSpeed;
        Velocity = velocity;
        MoveAndSlide();
    }

    public void AddToInventory (Node NodeToAdd) // метод добавления предмета в инвентарь
    {
        Inventory.Add(NodeToAdd);
        GetNode<Label>("CanvasLayer/LabelItemsNumber").Text = Inventory.Count.ToString()+"/8";
    }

    public override void _Process(double delta)
    {
        Label label = GetNode<Label>("CanvasLayer/CameraLabel");
        RayCast3D rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");
        rayCast.ForceRaycastUpdate();
        label.Text = rayCast.GetCollider() is IInteractable interactableCollider ? interactableCollider.GetTooltipText : ""; // задает текст подсказки при наведении на объект, с которым можно провзаимодействовать
        if (rayCast.GetCollider() is IInteractable interactable && Input.IsActionJustPressed("interact")) // если у объекта есть интерфейс IInteractable, то с ним можно провзаимодействовать
        {
            interactable.Interact(this) ;
        }

        if (rayCast.GetCollider() is IDamagable damagable && Input.IsActionJustPressed("attack")) // если у объекта есть интерфейс IDamagable, то его можно уничтожить
        {
            damagable.ReceiveDamage(5) ;
        }
        if (Inventory.Count >= 8) // условие победы
        {
            GetTree().ChangeSceneToFile("res://scenes/Win.tscn");
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion) // обработка мыши
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);
            Camera3D camera = GetNode<Camera3D>("Camera3D");
            camera.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
            Vector3 cameraRotation = camera.Rotation;
            cameraRotation.X = Mathf.Clamp(cameraRotation.X, Mathf.DegToRad(-70), Mathf.DegToRad(70));
            camera.Rotation = cameraRotation;
        }
        if (@event.IsActionPressed("quit")) // выход из игры
        {
            GetTree().Quit();
        }
    }

    public void ToggleReading(IReadable Readable) // Переключение состояния чтения Readable объекта
    {
        GetNode<Label>("CanvasLayer/ReadMenu/PanelContainer/MarginContainer/ScrollContainer/Label").Text = Readable.Text;
        GetNode<Control>("CanvasLayer/ReadMenu").Visible = !GetNode<Control>("CanvasLayer/ReadMenu").Visible;
        ObjectInHands = Readable;
        Input.MouseMode = GetNode<Control>("CanvasLayer/ReadMenu").Visible? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
    }

    public void CloseReadable () // Закрытие читемого объекта
    {
        if (ObjectInHands is IReadable interacteableObject) 
        {
            interacteableObject.Close(this);
        }
    }

	public void ReceiveDamage (float DamageAmount) // Если призрак ударил игрока то проигрыш
	{
        GetTree().ChangeSceneToFile("res://scenes/Lose.tscn");
	}

	public void Destroy() {} // не используется
	public void Interact(Node3D Source) {} // не используется
}
