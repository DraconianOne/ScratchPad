using Godot;
using System;

public partial class Player : Character
{
 
    public Vector2 ScreenSize;
    private Vector2 _cardinalDirection = Vector2.Down;
    private Vector2 _inputDirection = Vector2.Zero;

    public Vector2 Direction { get { return _inputDirection; }}

    private AnimationPlayer _animationPlayer;
    private StateMachine _stateMachine;
    
    public override void _Ready()
    {
        ScreenSize = GetViewportRect().Size;
        _animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        _stateMachine = GetNode<StateMachine>("StateMachine");
        _stateMachine.Initialize(this);
    }
    
    public void GetInput()
    {
       _inputDirection = new Vector2(
           Input.GetAxis("move_left", "move_right"), 
           Input.GetAxis("move_up", "move_down")
           ).Normalized();
    }

    public override void _Process(double delta) { GetInput(); }
    
    public override void _PhysicsProcess(double delta) { MoveAndSlide(); }

    public bool SetDirection()
    {
        Vector2 _newDirection = _cardinalDirection;
        if (_inputDirection == Vector2.Zero) return false;
        
        if (_inputDirection.Y == 0) _newDirection = _inputDirection.X < 0 ? Vector2.Left : Vector2.Right;
        if (_inputDirection.X == 0) _newDirection = _inputDirection.Y < 0 ? Vector2.Up : Vector2.Down;

        if (_newDirection == _cardinalDirection) return false;
        _cardinalDirection = _newDirection;
        
        return true;
    }
 
    //TODO Move this to Character class
    public void UpdateAnimation(string _state)
    {
        _animationPlayer.Play($"{_state}_{GetAnimDirection()}");
    }

    private String GetAnimDirection()
    {
        switch (_cardinalDirection)
        {
            case Vector2 v when v.Equals(Vector2.Up): return "up"; 
            case Vector2 v when v.Equals(Vector2.Right): return "right";
            case Vector2 v when v.Equals(Vector2.Left): return "left";
            default: return "down";
        }
    }
}
