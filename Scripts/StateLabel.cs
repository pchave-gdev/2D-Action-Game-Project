using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class StateLabel : Label
{
    [Export] StateMachine stateMachine;

    public override void _Process(double delta)
    {
        base._Process(delta);

        Text = stateMachine.get_current_state().getStateName().ToString();
    }


}
