using Godot;
using System;

public partial class IdleState : State
{
    private readonly string _stateName = "idle";
    
    public override void _Ready(){ _type = StateEnum.IDLE; }
    
    public override void Enter()
    {
        _char.UpdateAnimation(_stateName);
    }

    public override StateEnum Update(float delta)
    {
        if (_char.Direction != Vector2.Zero) return StateEnum.WALK;
        _char.Velocity = Vector2.Zero;
        return 0;
    }
}
