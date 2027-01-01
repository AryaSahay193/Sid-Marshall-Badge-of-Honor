using Godot;
using System;
using System.Collections.Generic;

public partial class DoorScript : Node2D {
	public event Action initiateSceneChange;
	public bool areaDetected, doorEntered = false;
	
	private GlobalData singletonReference;
	private SceneManager sceneManager;
	private PlayerScript playerController;
	private SpawnLocation spawnLocation;
	private PlayerEnter doorState;
	
	[ExportGroup("Attributes")]
	[Export] public String entranceID, exitID;
	[Export(PropertyHint.File, "*.tscn")] public String sceneLocation; // Accepts any .tscn file as a String (file path).

	[ExportGroup("References")]
	[Export] public Marker2D spawnPoint;

	[ExportGroup("Animations")]
	[Export] public AnimatedSprite2D doorAnimations;
	
	[ExportGroup("Collisions")]
	[Export] private Area2D playerDetection;

	[ExportGroup("Sound Effects")]
	[Export] private AudioStreamPlayer doorOpenSFX, doorCloseSFX;

    public override void _EnterTree() {
        sceneManager = GetNode<SceneManager>("/root/SceneManager");
		singletonReference = GetNode<GlobalData>("/root/GlobalData");
		singletonReference.doorScript = this;
		
		playerController = singletonReference.playerReference;
		doorState = singletonReference.playerDoorState;
		spawnLocation = singletonReference.spawnLocation;

		// GD.Print("Scene Location: " + sceneLocation);
		// GD.Print("Entrance ID: " + entranceID);
		// GD.Print("Exit ID: " + exitID);
    }

	public override void _Ready() {
		// ** doorState.sceneChange += () => sceneManager.sceneTransition(sceneLocation); **
		// if(singletonReference.insideBuilding) doorAnimations.Play("Default_Inside");
		// else doorAnimations.Play("Default_Outside");
		
		playerDetection.BodyEntered += playerEntered; //Signal which checks if player enters in front of door.
		playerDetection.BodyExited += playerExited; //Signal which checks if player exits the door.
		//sceneManager.sceneChanged += doorClosed;
	}

	private void playerEntered(Node2D player) {
		if(player is PlayerScript) areaDetected = true;
		else return;
	}

	private void playerExited(Node2D player) {
		if(player is PlayerScript) areaDetected = false;
		else return;
	}

	public void OpenDoor() {
		// GD.Print("Instance " + Name + " is opening");
		doorAnimations.Play("Enter_Inside"); 
		doorOpenSFX.Play();
	}

	public void CloseDoor() {
		doorCloseSFX.Play();
		doorAnimations.PlayBackwards("Enter_Outside"); 
		initiateSceneChange?.Invoke(); //Signal emitted when animation is finished playing.	
	}
}
