using Godot;
using System;
//using System.Numerics;

public partial class SixDOFCharacter : CharacterBody3D
{
	public float mouseSense = 0.0075f;
	public const float Speed = 0.5f;
	public const float JumpVelocity = 4.5f;
	private bool autoStop = true;
	public override void _Ready()
    {
        base._Ready();
		Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _Input(InputEvent @event)
    {
        base._Input(@event);
		if(@event is InputEventMouseMotion mouseMovement){
			Vector3 mouseMovementRelative = Transform.Basis * new Vector3(-mouseMovement.Relative.Y,-mouseMovement.Relative.X,0); 
			RotateY(mouseMovementRelative.Y * mouseSense);
			RotateX(mouseMovementRelative.X * mouseSense);
			RotateZ(mouseMovementRelative.Z * mouseSense);
		}
    }

    public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		// Add the gravity.
		/*
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}
		*/

		if(Input.IsActionJustPressed("DampenMovement")){
			autoStop = !autoStop;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		float RollAmmount = 0;
		if(Input.IsActionPressed("RollRight")){
			RollAmmount--;
		}
		if(Input.IsActionPressed("RollLeft")){
			RollAmmount++;
		}
		Vector3 RollRelative = Transform.Basis * new Vector3(0,0,RollAmmount);
		RotateZ(RollRelative.Z*0.06f);
		RotateY(RollRelative.Y*0.06f);
		RotateX(RollRelative.X*0.06f);

		float verticalAmmount = 0f;
		if(Input.IsActionPressed("Up")){
			verticalAmmount++;
		}
		if(Input.IsActionPressed("Down")){
			verticalAmmount--;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("Left", "Right", "Forward", "Backward");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, verticalAmmount, inputDir.Y));
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Y = direction.Y * Speed;
			velocity.Z = direction.Z * Speed;
			Velocity += velocity;
		}
		else if(autoStop)
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Y = Mathf.MoveToward(Velocity.Y, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
			Velocity = velocity;
		}

		
		MoveAndSlide();
	}
}
