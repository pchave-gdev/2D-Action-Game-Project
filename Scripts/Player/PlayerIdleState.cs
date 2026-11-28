using Godot;
using System;

public partial class PlayerIdleState : State
{

	private int stateName = (int)StateName.IDLE;

    public override void _Ready()
    {
        base._Ready();
    }

	public override StateName getStateName()
	{
        return (StateName)stateName;
    }

	public override void EnterState(StateMachine stateMachine)
	{
		stateMachine.animatedSprite.Play("IDLE");
	}

	public override void ExitState()
	{
		
	}

    public override void update(double delta, StateMachine stateMachine)
    {
		
		if( stateMachine.currenDirection != 0)
		{
			stateMachine.change_state(stateMachine.get_state(StateName.MOVE));
		}

		if (!stateMachine.characterBody.IsOnFloor())
		{
			stateMachine.change_state(stateMachine.get_state(StateName.FALL));
		}


		stateMachine.characterBody.MoveAndSlide();
    }

	public override void stateInput(InputEvent @event, StateMachine stateMachine)
	{
		if (Input.IsActionJustPressed("JumpKey"))
		{
			stateMachine.change_state(stateMachine.get_state(StateName.JUMP));
		}

		if (Input.IsActionJustPressed("AttackKey"))
		{
			stateMachine.change_state(stateMachine.get_state(StateName.ATTACK1));
		}
	}
}