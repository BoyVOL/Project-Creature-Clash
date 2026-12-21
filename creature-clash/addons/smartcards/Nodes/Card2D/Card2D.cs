using Godot;
using System;

[GlobalClass]
public partial class Card2D : DragArea2D
{
	void MoveWithCursor()
	{		
	}

	void ClickCheck(InputEvent @event)
	{
		if(@event is InputEventMouseButton)
		{
			InputEventMouseButton MouseButton = @event as InputEventMouseButton;
			if (MouseButton.IsPressed()){
				GD.Print(this.Name + @event);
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


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}