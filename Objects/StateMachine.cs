using Godot;
using System;
using System.Diagnostics;
using System.Resources;

public partial class StateMachine : Node2D
{
    [Export] public CharacterBody2D characterBody;
	[Export] public AnimatedSprite2D animatedSprite;

    [Export] public State starterState;

    private State currentState;

	public float currenDirection = 0;
	public float gravityForce = 0;

    public override void _Ready()
	{
        
        set_current_state(starterState);
        get_current_state().EnterState(this);
	}


    public State get_current_state()
    {
        return currentState;
    }

    public void set_current_state(State newState)
    {
        currentState = newState;
    }



    public State get_state(StateName name)
    {
        foreach(State child in GetChildren())
        {
            if (child.getStateName() == name)
            {
                return child;
            }
        }
        return null;
    }


    public void change_state(State toState)
    {
        State newState = get_state(toState.getStateName());
        currentState.ExitState();
        newState.EnterState(this);
        set_current_state(newState);

        //GD.Print(get_current_state().getStateName());
    }


    public override void _Process(double delta)
    {
        base._Process(delta);

        currentState.update(delta, this);

        //characterBody.MoveAndSlide();
    }


    	public override void _Input(InputEvent @event)
    {
        base._Input(@event);

        currenDirection = Input.GetActionStrength("RightKey", false) + (-Input.GetActionStrength("LeftKey", false));

        currentState.stateInput(@event, this);

	}

}
