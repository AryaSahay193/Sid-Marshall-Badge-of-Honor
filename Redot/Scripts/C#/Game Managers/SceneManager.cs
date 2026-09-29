using Godot;
using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

public sealed partial class SceneManager : CanvasLayer {
	public event Action sceneChanged; //Signal emitted when the scene finishes loading.

	[ExportGroup("Properties")]
	[Export] private float fadeDuration;
	[Export] private ColorRect screenTransition;

	[ExportGroup("References")]
	[Export(PropertyHint.File, "*.tscn")] private string doorPath; //Accepts any .tscn file.
	
	public String previousDoorID, currentDoorID;
	public String previousSpawnID, currentSpawnID;
	private PlayerScript playerController;
	private GlobalData singletonReference;
	private SpawnLocation spawnLocation;
	private DoorScript doorScript;
	private Node currentScene, previousScene;
	public Node2D sceneStorage;

	public override void _Ready() {
		singletonReference = GetNode<GlobalData>("/root/GlobalData");
		sceneStorage = GetNode<Node2D>("/root/GameWorld/Areas/"); // Path for stored scenes.
		playerController = singletonReference.playerReference;
		spawnLocation = singletonReference.spawnLocation;
		doorScript = singletonReference.doorScript;

		currentScene = sceneStorage.GetChild(0); // Sets current scene as current.
		// GD.Print(ResourceUid.UidToPath(doorScript.sceneLocation));
	}

	private void instantiateScene(String pathToScene) {
		previousScene = currentScene; // Stores the old scene as previous.
		Node2D sceneInstance = ResourceLoader.Load<PackedScene>(pathToScene).Instantiate<Node2D>();
		if(sceneInstance != null) {
			sceneInstance.GlobalPosition = playerController.GlobalPosition; // Sets the scene at the player's location.
			sceneStorage.AddChild(sceneInstance); // Adds the newly instantiated object as a child of the scene tree.
		} currentScene = sceneStorage.FindChild(sceneInstance.Name);
		// GD.Print("Previous Scene: " + previousScene.Name);
	}

	public void ChangeScene(String nextScenePath) {
		previousDoorID = doorScript.entranceID; // Saves previous door-spawn information.
		previousSpawnID = spawnLocation.entranceID; // Saves previous spawn-point information.
		
		//Change Scenes
		instantiateScene(nextScenePath); //Adds the new scene as a child.
		previousScene.QueueFree();
		// GD.Print("Current Scene: " + currentScene.Name);
		sceneChanged?.Invoke(); // Sends signal to finish Door State. 
		/*for(int childAmount = 0; childAmount <= sceneStorage.GetChildCount() - 1; childAmount++) sceneStorage.GetChild(childAmount).QueueFree();
		if(sceneStorage.GetChildCount() == 0) {
			instantiateScene(nextScenePath); // Adds the new scene as a child.
			sceneChanged?.Invoke(); // Sends signal to finish Door State.
		} else return;*/

		/*Node2D nextArea = GD.Load<PackedScene>(nextScenePath).Instantiate<Node2D>(); // Creates a copy of the scene.
		foreach(Node2D nodeChild in nextArea.GetChildren()) { // Runs through all children, if the node is a door then set the variable to the Door Entrance ID.
			if(nodeChild is DoorScript doorScript) connectingSceneID = doorScript.entranceID; // Get Door EntranceID.
		} nextArea.Free(); // Clears level from memory.
		
		if(previousSceneID == connectingSceneID) { 
			for(int childAmount = 0; childAmount <= sceneStorage.GetChildCount() - 1; childAmount++) sceneStorage.GetChild(childAmount).QueueFree();
			if(sceneStorage.GetChildCount() == 0) instantiateScene(nextScenePath); //Adds the new scene as a child.
			sceneChanged?.Invoke(); // Sends signal to finish Door State.
		} */
	}
}
