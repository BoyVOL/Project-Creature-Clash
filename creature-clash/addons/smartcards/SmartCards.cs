#if TOOLS
using Godot;
using System;

[Tool]
public partial class SmartCards : EditorPlugin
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
		LoadCustomNode("Card2D","Node2D");
		LoadCustomNode("CardCanvas","Node2D");
		GD.Print("SmartCards loaded");
		// Initialization of the plugin goes here.
	}

	public override void _ExitTree()
	{
		GD.Print("-------------------------------------------");
		RemoveCustomType("Card2D");
		RemoveCustomType("CardCanvas");
		GD.Print("SmartCards unloaded");
		// Clean-up of the plugin goes here.
	}
}
#endif
