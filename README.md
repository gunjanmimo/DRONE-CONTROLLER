# DRONE CONTROLLER Unity3D

This repo contains a unity3D environment to demonstrate drone controller physics. It is made using unity new Input System. 

### Goal
1. Adding Unity ML Agent to teach the flying mechanism
2. Pathfinding Algorithm for navigation
3. Target based reward and searching inside the Environment

### Requirements
Unity 6000.7

### Getting started
1. Add the free [Japanese Otaku City](https://assetstore.unity.com/packages/slug/20359) pack to your Unity account. Its files are not in this repo because of the Asset Store licence.
2. Open the project in Unity and import the pack from Window > Package Manager > My Assets. In the import window, untick `PQAssets`, both `Scripts` folders and `Scenes`: the game does not use them, and they add compiler warnings.
3. In the Unity Project window, move the imported `ZRNAssets` folder into `Assets/Game/ThirdParty`.
4. Open `Assets/Scene/DroneDelivery` and press Play.

### How to play
1. A delivery request appears at the bottom left with the pickup, the drop-off, the pay and the time limit. Press Enter or click the request to accept it. The clock starts.
2. Follow the arrow at the top to the blue beam and land on the pickup stand under it. After a moment the parcel moves from the shelf to the drone.
3. Follow the arrow to the green beam and land on the delivery stand to unload. You get paid in euros and the next request appears. A job pays €4 plus €2 for every 100 m between pickup and drop-off.

Being late costs 2% of the pay for every second, down to nothing after 50 seconds.

### Battery and charging
The battery holds 0.8 kWh. Hovering, speed, climbing and carrying a parcel all use energy, so slow and level flight takes you furthest. The panel at the top right shows the charge, the rough range, and the way to the nearest charger.

- Land on a yellow charging stand to charge. It costs €3 per kWh, so €2.40 for a full charge, and takes 20 seconds from empty. Take off whenever you like; you pay only for what you charged.
- Below 30% a yellow beam marks the nearest charger.
- When the battery is empty the drone comes down by itself and is towed to the nearest charger for €8. You keep the parcel, but the clock keeps running.
- Without enough money, charging and towing are on credit: the balance goes below zero and you earn it back.

All these numbers are in `Assets/Game/Settings/EnergySettings`.

### Controls
| Keys | Action |
| --- | --- |
| Enter, or click the request | Accept the delivery request |
| W / S | Pitch forward / back |
| A / D | Roll left / right |
| Left / Right arrow | Turn left / right |
| Up / Down arrow | Climb / descend |
| E / Q | Raise / lower the speed limit (20 to 100 km/h) |

### Project layout
- `Assets/Scene`: `DroneDelivery`, the scene to open and play
- `Assets/Game/Scripts/Flight`: flight controller, speed limit, rigidbody and engines
- `Assets/Game/Scripts/Input`: the script that reads the flight keys
- `Assets/Game/Scripts/Camera`: camera that follows the drone without tilting with it
- `Assets/Game/Scripts/Delivery`: jobs, stands, time limit, wallet and the target marker
- `Assets/Game/Scripts/Energy`: battery, charging, towing and their settings
- `Assets/Game/Scripts/UI`: the on-screen display
- `Assets/Game/Art`: drone model, stand, delivery box and marker materials, rounded panels for the screen, and our own materials for the city
- `Assets/Game/Prefabs`: the delivery box and the pickup, delivery and charging stands
- `Assets/Game/Settings`: key bindings, energy and price settings, and lighting settings
- `Assets/Game/ThirdParty`: the city pack (`ZRNAssets`, not in git)


This is repo is opened for all to reuse in their projects and anyone interested to contribute to my research on Reinforcement Learning and Cognitive Science, you can contact me. My mail id: gunjan.mtbpaul@gmail.com
