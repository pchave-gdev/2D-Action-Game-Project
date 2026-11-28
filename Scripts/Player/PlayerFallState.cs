using Godot;
using System;

public partial class PlayerFallState : State
{
	[Export] float gravityForce = 500;
	[Export] float moveVelocity = 200;

	float currentGravity = 0;

	StateName stateName = StateName.FALL;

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
		stateMachine.animatedSprite.Play("FALL");
		currentGravity = 0;
	}

	public void EnterState(StateMachine stateMachine, float gravity)
	{
		
	}

    public override void ExitState()
	{
		
	}

    public override void update(double delta, StateMachine stateMachine)
    {
        currentGravity += gravityForce * (float)delta;

		stateMachine.characterBody.Velocity = new Vector2(stateMachine.currenDirection * moveVelocity , currentGravity);

		if (stateMachine.characterBody.IsOnFloor())
		{
			stateMachine.change_state(stateMachine.get_state(StateName.IDLE));
		}

		stateMachine.characterBody.MoveAndSlide();
    }

    public override void stateInput(InputEvent inputEvent, StateMachine stateMachine)
    {

    }

}
