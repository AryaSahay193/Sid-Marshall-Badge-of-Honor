using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class LevelManager : Node2D { // AI Assistance was used, just to get an idea of how to handle multiple doors in one scene.
	[Export] private Node spawnStorage;
	
	private GlobalData singletonReference;
	private SceneManager sceneManager;
	private PlayerScript playerReference;
	private SpawnLocation spawnLocation;
	private DoorScript doorScript;
	
	public Dictionary<String, Vector2> doorInstances, spawnInstances;
	private Shape2D playerHeight;
	private float playerOffset;

	public override void _Ready() {
		doorInstances = new Dictionary<string, Vector2>(); // Creates a dictionary of undetermined size (number of doors will determine size).
		spawnInstances = new Dictionary<string, Vector2>(); // Creates a dictionary of undetermined size (number of spawns declared per level).
		playerHeight = playerReference.playerCollision.Shape;
		if(playerHeight is CapsuleShape2D capsuleCollision) playerOffset = capsuleCollision.Height * 0.5f;
		SetCharacterSpawn();
	}
	
	public override void _EnterTree() {
		singletonReference = GetNode<GlobalData>("/root/GlobalData");
		sceneManager = GetNode<SceneManager>("/root/SceneManager");
		playerReference = singletonReference.playerReference;
		doorScript = singletonReference.doorScript;
		singletonReference.levelManager = this;
		// SetCharacterSpawn();
	}

	public void SetCharacterSpawn() {
		foreach(Node2D nodeChild in spawnStorage.GetChildren()) {
			if(nodeChild is DoorScript doorNode /*&& !doorInstances.ContainsKey(doorNode.Name)*/) { // Looks for Node with a Door Script Type.
				doorInstances.Add(doorNode.entranceID, doorNode.GlobalPosition); // Adds the corresponding DoorIDs and location per door.
				// GD.Print(string.Join(", ", doorInstances.Keys));
			} else if(nodeChild is SpawnLocation spawnNode /*&& !spawnInstances.ContainsKey(spawnNode.Name)*/) { // Looks for Node with a Spawn Script Type
				spawnInstances.Add(spawnNode.entranceID, spawnNode.GlobalPosition); // Adds the corresponding DoorIDs and location per door.
				// GD.Print(string.Join(", ", spawnInstances.Keys));
			} 
		}
		
		GD.Print(sceneManager. GetTree().CurrentScene.Name + " has " + doorInstances.Count + " doors.");
		GD.Print(GetTree().CurrentScene.Name + " has " + spawnInstances.Count + " spawn-points.");
		
		if(doorInstances.ContainsKey(doorScript.entranceID) && doorInstances.Keys != null) { 
			playerReference.GlobalPosition = doorInstances[doorScript.entranceID]; // new Vector2(doorScript.GlobalPosition.X, doorScript.GlobalPosition.Y + playerOffset);
		} else if(spawnInstances.ContainsKey(spawnLocation.entranceID) && spawnInstances.Keys != null) { 
			playerReference.GlobalPosition = spawnInstances[spawnLocation.entranceID];// new Vector2(spawnLocation.GlobalPosition.X, spawnLocation.GlobalPosition.Y + playerOffset);
		}
	}
}
