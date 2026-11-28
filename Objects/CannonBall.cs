using Godot;
using System;

public partial class CannonBall : Node2D
{
    [Export] Area2D collisionArea;
    [Export] AnimatedSprite2D cannonBallSprite;
    [Export] int speed = 10;

    private int direction = -1; // Default direction is left
    private bool hasHit = false; // Flag to check if the cannonball has hit something

    public void _set_side(Side newSide)
    {
        switch (newSide)
        {
            case Side.LEFT:
                direction = -1;
                break;
            case Side.RIGHT:
                direction = 1;
                break;
        }
    }



    public override void _Ready()
    {
        cannonBallSprite.Play("Idle");
        collisionArea.Connect("body_entered", new Callable(this, "_on_body_entered"));
        cannonBallSprite.Connect("animation_finished", new Callable(this, "_on_animation_finished"));
        // Called when the node is added to the scene for the first time.
        // Initialization here
    }

    public override void _Process(double delta)
    {
        // Move the cannonball in its current direction at a constant speed
        cannonBallSprite.GlobalPosition += new Vector2(direction, 0) * speed * (float)delta;
    }

    private void _on_body_entered(Node body)
    {
        if (hasHit) return; // Ignore multiple hits
        hasHit = true;

        

        speed = 0; // Stop the cannonball from moving when it hits something
        Node playerNode = body.GetNodeOrNull("Player");
        if (playerNode != null)
        {
            GD.Print("Player hit by cannonball: " + playerNode.Name);
            // Handle player hit logic here
        }
        cannonBallSprite.Play("Explosion"); // Play explosion animation
    }

    private void _on_animation_finished()
    {
        if (hasHit)
        {
            GD.Print("Explosion animation finished, removing cannonball from scene.");
            QueueFree(); // Remove the cannonball from the scene after explosion animation finishes
        }
        /*if (animationName == "Explosion")
        {
            GD.Print("Explosion animation finished, removing cannonball from scene.");
            //queue_free(); // Remove the cannonball from the scene after explosion animation finishes
            QueueFree(); // Remove the cannonball from the scene after explosion animation finishes
        }*/
    }

}
