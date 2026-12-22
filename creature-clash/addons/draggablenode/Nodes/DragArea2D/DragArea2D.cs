using Godot;
using System;
using System.ComponentModel;

[GlobalClass]
public partial class DragArea2D : Area2D
{
	/// <summary>
	/// Скорость перетаскивания
	/// </summary>
	[Export]
	double DragSpeed = 200;

	[Export]
	double DragMargin = 20;

	[Export]
	bool Holding = false;

	/// <summary>
	/// This is where Node is heading to
	/// </summary>
	[Export]
	Vector2 DragTarget = Vector2.Zero;

	/// <summary>
	/// This is where you're grabbing the node
	/// </summary>
	[Export]
	Vector2 HoldOrigin = Vector2.Zero;

	protected void ClickCheck(InputEvent @event)
	{
		if(@event is InputEventMouseButton)
		{
			InputEventMouseButton MouseButton = @event as InputEventMouseButton;
			if (MouseButton.IsPressed()){
				HoldOrigin = MouseButton.Position - GlobalPosition;
				Holding = true;
			}
		}
	}

	protected bool LMBPressed()
	{
		return Input.IsMouseButtonPressed(MouseButton.Left);
	}

	protected Vector2 PivotGlobalPosition()
	{
		return GlobalPosition+DragTarget;
	}

	protected void UpdateTarget(InputEvent @event)
	{
		if (LMBPressed() && Holding)
		{
			if(@event is InputEventMouseMotion)
			{
				InputEventMouseMotion MouseMotion = @event as InputEventMouseMotion;
				DragTarget = MouseMotion.Position;
			}
		}
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

    public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
    {
		ClickCheck(@event);
        base._InputEvent(viewport, @event, shapeIdx);
    }

    public override void _Input(InputEvent @event)
    {
        base._Input(@event);
		UpdateTarget(@event);
    }


    public override void _Process(double delta)
    {
        base._Process(delta);
		if (!LMBPressed()) Holding = false;
    }
}
