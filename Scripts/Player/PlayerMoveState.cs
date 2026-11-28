using Godot;
using System;

public partial class PlayerMoveState : State
{
	[Export] int moveVelocity = 200;

	private StateName stateName = StateName.MOVE;
	public override StateName getStateName()
	{
		return stateName;
	}

	public override void EnterState(StateMachine stateMachine)
	{
		stateMachine.animatedSprite.Play("RUN");
		//MOVE LEFT
		if (stateMachine.currenDirection < 0)
		{
			stateMachine.animatedSprite.FlipH = true;
			
		}
		//MOVE RIGHT
		if (stateMachine.currenDirection > 0)
		{
			stateMachine.animatedSprite.FlipH = false;
		}

	}
	public override void ExitState()
	{
		
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public override void update(double delta, StateMachine stateMachine)
    {


		stateMachine.characterBody.Velocity = new Vector2(stateMachine.currenDirection * moveVelocity , 0);

		if ( stateMachine.currenDirection == 0 && stateMachine.characterBody.Velocity == Vector2.Zero)
		{
			stateMachine.change_state(stateMachine.get_state(StateName.IDLE));
		}

		if (!stateMachine.characterBody.IsOnFloor())
		{
			stateMachine.change_state(stateMachine.get_state(StateName.FALL));
		}

		stateMachine.characterBody.MoveAndSlide();
        //throw new NotImplementedException();
    }

    public override void stateInput(InputEvent inputEvent, StateMachine stateMachine)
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
