using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class StateMachine : Node
{

    [Export] public NodePath initalState;
    
    private Dictionary<StateEnum, State> _states;
    private State _currentState;
    private State _prevState;

    public void Initialize(Player player)
    {
        _states = GetChildren().OfType<State>().ToDictionary(s => s.StateType,  s => s);
                
        foreach (var s in _states)
        {
            s.Value.Ready();
            s.Value.Exit();
        }
            
        _currentState = GetNode<State>(initalState);        
        _currentState.SetPlayer(player);
        _currentState.Enter();
        ProcessMode = ProcessModeEnum.Inherit;
    }
    
    
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Disabled;
    }

    public void ChangeState(StateEnum newState)
    {
        if (newState == StateEnum.NONE || !_states.ContainsKey(newState) || _currentState == _states[newState]) return;
        
        if(_currentState != null) _currentState.Exit();
        _prevState = _currentState;
        _currentState = _states[newState];
        _currentState.Enter();
    }
        
    public void ChangeStateOld(State newState)
    {
        if (newState == null || newState == _currentState) return;

        if (_currentState != null) _currentState.Exit();

        _prevState = _currentState; //Not currently used - for future enhancement. Possibly YAGNI
        _currentState = newState;
        _currentState.Enter();
    }
    
    public override void _Process(double delta)
    {
        ChangeState(_currentState.Update((float)delta));
    }
    
    public override void _PhysicsProcess(double delta)
    {
        ChangeState(_currentState.PhysicsUpdate((float)delta));
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        ChangeState(_currentState.HandleInput(@event));
    }

}
