using Godot;

/// Находит видимые цели в зоне, проверяя препятствия лучом каждый физический тик.
[GlobalClass]
public partial class VisibilityComponent : Area3D
{
    [Export] public RayCast3D SightRay { get; set; }
    [Export] public Vector3 SightOffset { get; set; } = new(-0.33f, 0.4f, -0.53f);
    public Node3D VisiblePlayer { get; private set; }
    public Node3D VisibleDamageable { get; private set; }

    public override void _Ready()
    {
        if (SightRay == null)
        {
            GD.PushWarning("VisibilityComponent: назначьте SightRay в инспекторе.");
            SetPhysicsProcess(false);
            return;
        }
        SightRay.Enabled = true;
        SightRay.Position = SightOffset;
        // Коллизии владельца не должны заслонять ему обзор.
        ExcludeCollisions(GetParent());
    }

    private void ExcludeCollisions(Node node)
    {
        if (node is CollisionObject3D collision) SightRay.AddException(collision);
        foreach (Node child in node.GetChildren()) ExcludeCollisions(child);
    }

    public override void _PhysicsProcess(double delta)
    {
        VisiblePlayer = null;
        VisibleDamageable = null;
        float playerDistance = float.PositiveInfinity;
        float damageableDistance = float.PositiveInfinity;
        foreach (Node3D body in GetOverlappingBodies())
            Consider(body, ref playerDistance, ref damageableDistance);
        foreach (Node3D area in GetOverlappingAreas())
            Consider(area, ref playerDistance, ref damageableDistance);
    }

    private void Consider(Node3D collider, ref float playerDistance, ref float damageableDistance)
    {
        Node3D target = FindTarget(collider);
        if (target == null || target == GetParent() || target.IsQueuedForDeletion()
            || target is Door door && door.IsDestroyed) return;

        Vector3 aimPoint = GetAimPoint(collider);
        float distance = SightRay.GlobalPosition.DistanceSquaredTo(aimPoint);
        bool player = target is Player;
        if (distance >= (player ? playerDistance : damageableDistance)) return;

        SightRay.TargetPosition = SightRay.ToLocal(aimPoint);
        SightRay.ForceRaycastUpdate();
        if (SightRay.GetCollider() is not Node hit || FindTarget(hit) != target) return;

        if (player) { VisiblePlayer = target; playerDistance = distance; }
        else { VisibleDamageable = target; damageableDistance = distance; }
    }

    private static Vector3 GetAimPoint(Node3D collider)
    {
        // Начало координат тела может находиться у ног, за пределами коллизии.
        foreach (Node child in collider.GetChildren())
            if (child is CollisionShape3D shape && !shape.Disabled && shape.Shape != null)
                return shape.GlobalPosition;
        return collider.GlobalPosition;
    }

    private static Node3D FindTarget(Node node)
    {
        for (Node current = node; current != null; current = current.GetParent())
            if (current is Player || current is IDamageable)
                return current as Node3D;
        return null;
    }
}
