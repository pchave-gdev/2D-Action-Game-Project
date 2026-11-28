using System.Collections;
using Godot;

public partial class StarEnemy : Node2D
{
    [Export] CharacterBody2D body;
    [Export] AnimatedSprite2D starAnimatedSprite;
    [Export] Timer timer;
    [Export] RayCast2D leftLedgeDetection;
    [Export] RayCast2D rightLedgeDetection;

    [Export] Area2D playerDetectionArea;
    
    [Export] int walkVelocity = 20;
    [Export] float chaseVelocity = 50;

    CharacterBody2D player;

    int wanderingDecision = 0;

    private enum StateMode{
        WANDERING = 0,
        CHASING =1
    }


    StateMode stateMode;

    public override void _Ready()
    {
        playerDetectionArea.Connect("body_entered", new Callable(this, "_on_body_entered"));

        _enter_wandering_state();

    }

    void _on_body_entered(Node body)
    {
        Node playerNode = body.GetNodeOrNull("Player");

        if (playerNode != null)
        {
            GD.Print("Player detected: " + playerNode.Name);
            player = body as CharacterBody2D;
            _enter_chasing_state();
        }
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        switch (stateMode)
        {
            case StateMode.WANDERING:
                _wandering_process();
                break;
            case StateMode.CHASING:
                _chasing_process();
                break; 
        }

        //GD.Print("Star Enemy Velocity: " + body.Velocity);

        body.MoveAndSlide();
    }

    void _enter_wandering_state()
    {
        stateMode = StateMode.WANDERING;
        
        timer.Timeout += () =>
        {
            //GD.Print("Wandering Timer Timeout");
            wanderingDecision = GD.RandRange(0, 2);
            timer.WaitTime = GD.RandRange(1, 3);
        };

        timer.Start();
    }

    void _exit_wandering_state()
    {
        timer.Stop();
    }


    void _wandering_process()
    {
        //int direction = starAnimatedSprite.FlipH ? -1 : 1;

        body.Velocity = Vector2.Zero;
        switch (wanderingDecision)
        {
            case 0:
                if (rightLedgeDetection.IsColliding())
                {
                    //starAnimatedSprite.Play("RUN");
                    starAnimatedSprite.FlipH = true;
                    body.Velocity = Vector2.Right * walkVelocity;
                }
                break;
            case 1:
                if (leftLedgeDetection.IsColliding())
                {
                    //starAnimatedSprite.Play("RUN");
                    starAnimatedSprite.FlipH = false;
                    body.Velocity = -Vector2.Right * walkVelocity;
                }
                break;
            case 2:
                //starAnimatedSprite.Play("IDLE");
                body.Velocity = Vector2.Zero;
                break;
        }

        if(body.GetRealVelocity().X != 0)
        {
            //GD.Print("Star Enemy is moving");
            starAnimatedSprite.Play("RUN");
        }
        else
        {
            starAnimatedSprite.Play("IDLE");
        }
        
    }

    void _enter_chasing_state()
    {
        stateMode = StateMode.CHASING;
    }

    void _chasing_process()
    {
        if (player == null)
        {
            GD.Print("Player reference is null. Cannot chase.");
            return;
        }

        //Checks the direction in relation of itself and the player, then normalizes it to get a unit vector
        Vector2 direction = player.GlobalPosition - body.GlobalPosition;
        direction.Normalized();

        if (direction.X < 0)
        {
            starAnimatedSprite.FlipH = false;
            if (leftLedgeDetection.IsColliding())
            {
                //GD.Print("Star Enemy is moving left");
                body.Velocity = new Vector2(direction.X * chaseVelocity, body.Velocity.Y);
            }
            else
            {
                //GD.Print("Star Enemy is at the edge, cannot move left");
                body.Velocity = Vector2.Zero;
            }
        }
        else
        {
            starAnimatedSprite.FlipH = true;
            if (rightLedgeDetection.IsColliding())
            {
                //GD.Print("Star Enemy is moving right");
                body.Velocity = new Vector2(direction.X * chaseVelocity, body.Velocity.Y);
            }
            else
            {
                //GD.Print("Star Enemy is at the edge, cannot move right");
                body.Velocity = Vector2.Zero;
            }
        }

        //Sets the velocity of the star enemy to move towards the player, maintaining its current Y velocity
        //body.Velocity = new Vector2(direction.X * chaseVelocity, body.Velocity.Y);


        if(body.GetRealVelocity().X != 0)
        {
            //GD.Print("Star Enemy is moving");
            starAnimatedSprite.Play("RUN");
        }
        else
        {
            starAnimatedSprite.Play("IDLE");
        }
    }

}
