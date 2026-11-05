using Godot;
using System;

public partial class KnightJumpState : State
{

	[Export] float gravityForce = 500;
	[Export] float JumpForce = 300;
	[Export] float moveVelocity = 200;

	StateName stateName = StateName.JUMP;
	float currentGravity = 0;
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
		stateMachine.animatedSprite.Play("JUMP");
        currentGravity = -JumpForce;
		stateMachine.characterBody.Velocity = new Vector2(currentGravity, 0);
    }

    public override void ExitState()
	{
		currentGravity = 0;
	}

    public override void update(double delta, StateMachine stateMachine)
    {
        currentGravity += gravityForce * (float)delta;

		stateMachine.characterBody.Velocity = new Vector2(stateMachine.currenDirection * moveVelocity , currentGravity);

		if (currentGravity > 0)
		{
			stateMachine.change_state(stateMachine.get_state(StateName.FALL));
		}

		stateMachine.characterBody.MoveAndSlide();
    }

    public override void stateInput(InputEvent inputEvent, StateMachine stateMachine)
    {
        //throw new NotImplementedException();
    }

}
