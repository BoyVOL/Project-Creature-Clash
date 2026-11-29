#if TOOLS
using Godot;
using System;

[Tool]
public partial class SmartCards : EditorPlugin
{
    String GlobalPath;
	public override void _EnterTree()
	{
        GlobalPath = ((Resource)GetScript()).ResourcePath.GetBaseDir();
		GD.Print("SmartCards loaded");
		// Initialization of the plugin goes here.
	}

	public override void _ExitTree()
	{
		GD.Print("SmartCards unloaded");
		// Clean-up of the plugin goes here.
	}
}
#endif
