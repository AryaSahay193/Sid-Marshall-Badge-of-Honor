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
	public Stack<Node> sceneHistory;
	public Node2D sceneStorage;
	private Node currentScene, previousScene;
	private Vector2 targetPosition;
	private PlayerEnter playerDoorState;
	private PlayerScript playerController;
	private GlobalData singletonReference;
	private SpawnLocation spawnLocation;
	private LevelManager levelManager;
	private DoorScript doorScript;

	public override void _Ready() {
		singletonReference = GetNode<GlobalData>("/root/GlobalData");
		sceneStorage = GetNode<Node2D>("/root/GameWorld/Areas/"); // Path for stored scenes.
		playerDoorState = singletonReference.playerDoorState;
		playerController = singletonReference.playerReference;
		spawnLocation = singletonReference.spawnLocation;
		levelManager = singletonReference.levelManager;
		doorScript = singletonReference.doorScript;
		sceneHistory = new Stack<Node>();

		// currentScene = sceneStorage.GetChild(0); // Sets loaded scene as current.
		sceneHistory.Push(sceneStorage.GetChild(0)); // Sets current scene as current.
		previousSpawnID = spawnLocation.entranceID; // Saves previous spawn-point information.
		previousDoorID = doorScript.entranceID; // Saves previous door-spawn information.
	}

	private void InstantiateScene(String pathToScene) {
		previousScene = sceneStorage.GetChild(0); // Saves the old scene in a new variable.
		Node2D sceneInstance = ResourceLoader.Load<PackedScene>(pathToScene).Instantiate<Node2D>();
		if(previousScene != sceneInstance && sceneInstance != null) {
			sceneInstance.GlobalPosition = Vector2.Zero; // Set the new scene at (0, 0).
			sceneStorage.AddChild(sceneInstance); // Adds the newly instantiated object as a child of the scene tree.
			currentScene = sceneStorage.FindChild(sceneInstance.Name); // Sets newly instantiated scene as current.
			previousScene.QueueFree(); // Deletes the old scene.
			/* foreach(Node2D nodeChild in sceneInstance.GetNode("Spawns").GetChildren()) { // Checks for doors or spawn points
				if(nodeChild is DoorScript door && door.entranceID == previousDoorID) targetPosition = doorScript.GlobalPosition;
				else if(nodeChild is SpawnLocation spawn && spawn.entranceID == previousSpawnID) targetPosition = spawnLocation.GlobalPosition;
				playerController.GlobalPosition = targetPosition; // Places the character to the respective door/spawn.
			} */ sceneHistory.Push(currentScene);
			// GD.Print(playerController.GlobalPosition);
			// GD.Print(previousDoorID);
			// GD.Print(previousSpawnID);
		} 
	}

	public void ChangeScene(String nextScenePath) { // Code to change scenes
		InstantiateScene(nextScenePath); //Adds the new scene as a child.
		sceneChanged?.Invoke(); // Sends signal to finish Door State.
	}
}
