using Godot;
using System;

[GlobalClass]
public partial class DragCanvas2D : Node2D
{
	void AdjustViewport()
	{
		Viewport ParentViewport = this.GetViewport();
		ParentViewport.PhysicsObjectPickingSort = true;
		ParentViewport.PhysicsObjectPickingFirstOnly = true;
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AdjustViewport();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
