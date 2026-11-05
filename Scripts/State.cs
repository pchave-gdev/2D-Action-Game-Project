using Godot;
using System;

public enum StateName
{
	MOVE = 0,
	JUMP = 1,
	ATTACK1 = 2,
	IDLE = 3,
	FALL = 4,
	ATTACK2 = 5,
	ATTACK3 = 6
}

public abstract partial  class State : Node
{
	public abstract StateName getStateName();

	public abstract void EnterState(StateMachine stateMachine);
	public abstract void ExitState();

	public abstract void update(double delta, StateMachine stateMachine);

	public abstract void stateInput(InputEvent inputEvent, StateMachine stateMachine);
}
