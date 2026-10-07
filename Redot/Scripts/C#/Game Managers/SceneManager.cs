using Godot;
using System;
using System.Collections.Generic;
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
	public Stack<Node> sceneHistory = new Stack<Node>();
	private PlayerEnter playerDoorState;
	private PlayerScript playerController;
	private GlobalData singletonReference;
	private SpawnLocation spawnLocation;
	private DoorScript doorScript;
	private Node currentScene, previousScene, nextScene;
	public Node2D sceneStorage;

	public override void _Ready() {
		singletonReference = GetNode<GlobalData>("/root/GlobalData");
		sceneStorage = GetNode<Node2D>("/root/GameWorld/Areas/"); // Path for stored scenes.
		playerDoorState = singletonReference.playerDoorState;
		playerController = singletonReference.playerReference;
		spawnLocation = singletonReference.spawnLocation;
		doorScript = singletonReference.doorScript;

		// currentScene = sceneStorage.GetChild(0); // Sets loaded scene as current.
		sceneHistory.Push(sceneStorage.GetChild(0)); // Sets current scene as current.
	}

	private void InstantiateScene(String pathToScene) {
		previousScene = sceneStorage.GetChild(0); // Saves the old scene in a new variable.
		Node2D sceneInstance = ResourceLoader.Load<PackedScene>(pathToScene).Instantiate<Node2D>();
		if(previousScene != sceneInstance && sceneInstance != null) {
			sceneInstance.GlobalPosition = playerController.GlobalPosition; // Sets the scene at the player's location.
			sceneStorage.AddChild(sceneInstance); // Adds the newly instantiated object as a child of the scene tree.
			currentScene = sceneStorage.FindChild(sceneInstance.Name); // Sets newly instantiated scene as current.
			previousScene.QueueFree(); // Deletes the old scene.
			sceneHistory.Push(currentScene);
		} // GD.Print(sceneHistory.Peek().Name);
	}

	public void ChangeScene(String nextScenePath) {
		previousDoorID = doorScript.entranceID; // Saves previous door-spawn information.
		previousSpawnID = spawnLocation.entranceID; // Saves previous spawn-point information.

		//Change Scenes
		//if(doorScript.entranceID == previousDoorID || spawnLocation.entranceID == previousSpawnID) {
			InstantiateScene(nextScenePath); //Adds the new scene as a child.
			sceneChanged?.Invoke(); // Sends signal to finish Door State.
		// } 
	}
}
