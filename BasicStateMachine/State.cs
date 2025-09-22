using Godot;
using System;

public partial class State : Node
{
    
    protected StateEnum _type = StateEnum.NONE;
    public StateEnum StateType {get{return _type;}}   
    protected static Player _char { get; private set; } //TODO This should probably be Character and probably shouldn't be static

    public void SetPlayer(Player player)
    {
        _char = player;
    }
    
    public virtual void Enter() {}
    public virtual void Exit() {}
   
    public virtual void Ready() {}

    public virtual StateEnum Update(float delta) { return 0; }
    public virtual StateEnum PhysicsUpdate(float delta) { return 0; }
    public virtual StateEnum HandleInput(InputEvent @event) { return 0; }
    
}
