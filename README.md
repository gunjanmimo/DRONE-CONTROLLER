# DRONE CONTROLLER Unity3D

This repo contains a unity3D environment to demonstrate drone controller physics. It is made using unity new Input System. 

### Goal
1. Adding Unity ML Agent to teach the flying mechanism
2. Pathfinding Algorithm for navigation
3. Target based reward and searching inside the Environment

### Requirements
Unity 6000.7

### Getting started
1. Open the project in Unity.
2. Open `Assets/Game Assets/SimpleNaturePack/Scenes/SimpleNaturePack_Demo`.
3. Press Play.

### Controls
| Keys | Action |
| --- | --- |
| W / S | Pitch forward / back |
| A / D | Roll left / right |
| Left / Right arrow | Turn left / right |
| Up / Down arrow | Climb / descend |

### Project layout
- `Assets/Scripts/Flight`: flight controller, rigidbody and engines
- `Assets/Scripts/Input`: keyboard bindings and the script that reads them
- `Assets/Scripts/Camera`: camera that follows the drone without tilting with it
- `Assets/Scenes`: Unity's sample scene
- `Assets/Game Assets`: environment art and the demo scene
- `FlightPhysicsDraft`: flight physics work in progress. Unity ignores this folder.


This is repo is opened for all to reuse in their projects and anyone interested to contribute to my research on Reinforcement Learning and Cognitive Science, you can contact me. My mail id: gunjan.mtbpaul@gmail.com
