using Godot;
using System;

public partial class WalkState : State
{
    [Export]
    public int Speed { get; set; } = 400;
    
    private readonly string _stateName = "walk";
    
    public override void _Ready(){ _type = StateEnum.WALK; }
    public override void Enter() {
    
        _char.UpdateAnimation(_stateName);
    }
    
    public override StateEnum Update(float delta)
    {
        if(_char.Direction == Vector2.Zero) return StateEnum.IDLE;
        
        _char.Velocity = _char.Direction * Speed;
        
        if(_char.SetDirection()) _char.UpdateAnimation(_stateName);
        
        return StateEnum.WALK;
    }
}
