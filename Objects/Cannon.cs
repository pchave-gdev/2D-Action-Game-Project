using Godot;
using System;


public enum Side {
    LEFT = 0,
    RIGHT = 1
}

public partial class Cannon : Node2D
{


    [Export] Side side;
    [Export] AnimatedSprite2D FireAnimatedSprite;
    [Export] AnimatedSprite2D cannonAnimatedSprite;
    [Export] Timer fireTimer;
    [Export] float minFireInterval = 2.0f; // Minimum time between shots in seconds
    [Export] float maxFireInterval = 5.0f; // Maximum time between
    [Export] Node2D BallSpawner;
    [Export] PackedScene cannonBallScene;

    public override void _Ready()
    {
        fireTimer.Connect("timeout", new Callable(this, "_on_fire_timer_timeout"));
        fireTimer.WaitTime = GD.RandRange(minFireInterval, maxFireInterval); // Set the timer to a random time between the minimum and maximum intervals
        fireTimer.Start(); // Start the timer
        
        switch (side)
        {
            case Side.LEFT:
                Scale = new Vector2(1, 1);
                break;
            case Side.RIGHT:
                Scale = new Vector2(-1, 1);
                break;
        }

        GD.Print(BallSpawner.GlobalPosition);
    }

    void _on_fire_timer_timeout()
    {
        cannonAnimatedSprite.Play("FireAntecipation");
        fireTimer.WaitTime = GD.RandRange(minFireInterval, maxFireInterval); // Set the timer to a random time between the minimum and maximum intervals
    }

    public override void _Process(double delta)
    {
        if (cannonAnimatedSprite.Animation == "FireAntecipation" && cannonAnimatedSprite.Frame == 2)
        {
            FireAnimatedSprite.Play("FireEffect");
            cannonAnimatedSprite.Play("Fire");

            // Instantiate a new cannonball and set its side based on the cannon's side
            //cannonBallScene.Instantiate<CannonBall>()._set_side(newSide: side);
            CannonBall cannonBall = cannonBallScene.Instantiate<CannonBall>();
            cannonBall._set_side(side);
            BallSpawner.AddChild(cannonBall);
        }
        else if (cannonAnimatedSprite.Animation == "Fire" && cannonAnimatedSprite.Frame == 2)   
        {
            //FireAnimatedSprite.Play("idle");
            //cannonAnimatedSprite.Play("idle");
        }
    }
}
