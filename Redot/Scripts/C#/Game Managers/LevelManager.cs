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
		playerHeight = playerReference.playerCollision.Shape;
		if(playerHeight is CapsuleShape2D capsuleCollision) playerOffset = capsuleCollision.Height * 0.5f;
	}
	
	public override void _EnterTree() {
		doorInstances = spawnInstances = new Dictionary<string, Vector2>(); // Creates a dictionary of undetermined size (number of doors/spawns will determine size).
		singletonReference = GetNode<GlobalData>("/root/GlobalData");
		sceneManager = GetNode<SceneManager>("/root/SceneManager");
		playerReference = singletonReference.playerReference;
		doorScript = singletonReference.doorScript;
		singletonReference.levelManager = this;
		SetCharacterSpawn();
	}

	public void SetCharacterSpawn() {
		GD.Print(spawnStorage.GetChildCount());
		foreach(Node2D nodeChild in spawnStorage.GetChildren()) {
			if(nodeChild is DoorScript doorNode && !doorInstances.ContainsKey(doorNode.Name)) { // Looks for Node with a Door Script Type.
				doorInstances.Add(doorNode.entranceID, doorNode.GlobalPosition); // Adds the corresponding DoorIDs and location per door.		
			} else if(nodeChild is SpawnLocation spawnNode && !spawnInstances.ContainsKey(spawnNode.Name)) { // Looks for Node with a Spawn Script Type
				// if(doorNode.entranceID == sceneManager.previousDoorID) playerReference.GlobalPosition = new Vector2(doorNode.GlobalPosition.X, doorNode.GlobalPosition.Y + playerOffset);
				spawnInstances.Add(spawnNode.entranceID, spawnNode.GlobalPosition); // Adds the corresponding DoorIDs and location per door.
			}
		}

		GD.Print("Numbers of doors in " + GetTree().CurrentScene.Name + " has " + doorInstances.Keys.Count + " doors.");
		GD.Print(GetTree().CurrentScene.Name + " has " + spawnInstances.Keys.Count + "spawn points.");	
		
		if(doorInstances.ContainsKey(doorScript.entranceID) && doorInstances.Keys != null) { 
			playerReference.GlobalPosition = doorInstances[doorScript.entranceID]; // new Vector2(doorScript.GlobalPosition.X, doorScript.GlobalPosition.Y + playerOffset);
		} else if(spawnInstances.ContainsKey(spawnLocation.entranceID) && spawnInstances.Keys != null) { 
			playerReference.GlobalPosition = spawnInstances[spawnLocation.entranceID];// new Vector2(spawnLocation.GlobalPosition.X, spawnLocation.GlobalPosition.Y + playerOffset);
		}
	}
}