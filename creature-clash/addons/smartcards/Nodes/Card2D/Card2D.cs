using Godot;
using System;

[GlobalClass]
public partial class Card2D : Area2D
{
	void MoveWithCursor()
	{		
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

    public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
    {
		GD.Print(this.Name + " input");
        base._InputEvent(viewport, @event, shapeIdx);
    }


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}