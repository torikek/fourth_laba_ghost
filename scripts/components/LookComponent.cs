// скрипт отвечает за lookcomponent
using Godot;

/// отвечает за поворот тела и камеры мышью
public partial class LookComponent : Node
{
    // хранит данные mousesensitivity
    [Export] public float MouseSensitivity { get; set; } = 0.002f;
    // хранит данные maxpitchdegrees
    [Export] public float MaxPitchDegrees { get; set; } = 70f;
    // хранит данные enabled
    public bool Enabled { get; set; }
    // хранит данные camera
    private Camera3D _camera;
    // хранит данные body
    private Node3D _body;
    // подготавливает узел и подключает компоненты
    public override void _Ready()
    {
        _camera = GetParent<Camera3D>();
        _body = _camera.GetParent<Node3D>();
    }
    // обрабатывает ввод игрока
    public override void _Input(InputEvent @event)
    {
        if (!Enabled || @event is not InputEventMouseMotion motion) return;
        _body.RotateY(-motion.Relative.X * MouseSensitivity);
        Vector3 rotation = _camera.Rotation;
        rotation.X = Mathf.Clamp(rotation.X - motion.Relative.Y * MouseSensitivity,
            -Mathf.DegToRad(MaxPitchDegrees), Mathf.DegToRad(MaxPitchDegrees));
        _camera.Rotation = rotation;
    }
}
