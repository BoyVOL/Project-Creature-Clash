#if TOOLS
using Godot;
using System;

[Tool]
public partial class DraggableNode : EditorPlugin
{
    String GlobalPath;

	void LoadCustomNode(string NodeName, string basaetype = "Node"){
        AddCustomType(NodeName, basaetype, GD.Load<Script>(GlobalPath + "/Nodes/"+NodeName+"/"+NodeName+".cs"),
        GD.Load<Texture2D>(GlobalPath + "/Nodes/"+NodeName+"/icon.png"));
		GD.Print("- " + NodeName + " Node loaded");
	}

	public override void _EnterTree()
	{
		GD.Print("-------------------------------------------");
        GlobalPath = ((Resource)GetScript()).ResourcePath.GetBaseDir();
		LoadCustomNode("DragArea2D","Area2D");
		LoadCustomNode("DragCanvas2D","Node2D");
		GD.Print("DraggableNode loaded");
		// Initialization of the plugin goes here.
	}

	public override void _ExitTree()
	{
		GD.Print("-------------------------------------------");
		RemoveCustomType("DragArea2D");
		RemoveCustomType("DragCanvas2D");
		GD.Print("DraggableNode unloaded");
		// Clean-up of the plugin goes here.
	}
}
#endif
