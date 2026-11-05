using Godot;
using System;

public partial class Attack1State : State
{

	StateName stateName = StateName.ATTACK1;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public override StateName getStateName()
    {
        return stateName;
    }

    public override void EnterState(StateMachine stateMachine)
    {
        stateMachine.animatedSprite.Play("ATTACK_1");
    }

    public override void ExitState()
    {
       
    }

    public override void update(double delta, StateMachine stateMachine)
    {
		stateMachine.characterBody.Velocity = Vector2.Zero;
        if (!stateMachine.animatedSprite.IsPlaying()){
			stateMachine.change_state(stateMachine.get_state(StateName.IDLE));
		}
    }

    public override void stateInput(InputEvent inputEvent, StateMachine stateMachine)
    {
        
    }

}
