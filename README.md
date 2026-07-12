# Unity Survival RPG

This repository contains the source code for a 3D survival game developed with Unity. It demonstrates gameplay systems such as modular AI, inventory management, crafting, building mechanics, and game state serialization using C#.

---

## Features

- First-person controller
- Inventory system
- Crafting system
- Building system
- Save & Load
- Animal AI
- Enemy AI
- Day/Night cycle
- Resource gathering
- Interactive environment

---

## Core Systems Architecture

This project uses a modular architecture where each gameplay loop is isolated into dedicated systems:

### 1. Finite State Machine AI System
The game features animal and enemy AI systems driven by Unity's NavMesh and Animator State Machines:
- **State Pattern**: AI transitions are controlled by subclassed `StateMachineBehaviour` scripts, keeping update logic lightweight and component-based.
- **AI Controllers**: See [EnemyAI.cs](Assets/Scripts/AI/EnemyAI.cs) for detection and patrolling logic, and [BearWalkState.cs](Assets/Scripts/AI/States/BearWalkState.cs) for state-based NavMesh movements.

### 2. Building & Placement System
Players can build foundations, walls, and ceilings in real-time:
- **Ghost Preview**: Renders a semi-transparent guide of the item before placement.
- **Snapping & Validation**: Handles collisions and validates structural placements using bounding box checks.
- **Scripts**: Check out [PlacementSystem.cs](Assets/Scripts/BuildSystem/PlacementSystem.cs) and [ConstructionManager.cs](Assets/Scripts/BuildSystem/ConstructionManager.cs).

### 3. Inventory & Crafting System
A grid-based item inventory with dynamic item slots and crafting recipes:
- **Drag & Drop UI**: Implements drag-and-drop interactions for sorting items.
- **Recipe Matching**: Crafts placeables or survival tools dynamically based on player resources.
- **Scripts**: Refer to [InventorySystem.cs](Assets/Scripts/Inventory/InventorySystem.cs) and [CraftingSystem.cs](Assets/Scripts/Inventory/CraftingSystem.cs).

### 4. Custom Serialization & Save/Load System
Implements local state persistence for all game progress:
- **JSON Serialization**: Automatically converts game variables, player status, built structures, and spawned items into structured JSON data.
- **Procedural Reconstruction**: Dynamically reinstantiates objects from the `Resources` folder upon loading the save game.
- **Scripts**: Refer to [SaveManager.cs](Assets/Scripts/Managers/SaveManager.cs) and [PlayerData.cs](Assets/Scripts/Data/PlayerData.cs).

### 5. Player Controller & Environment Interactions
- **First-Person Physics Controller**: Handles walking, sprinting, jumping, swimming, and gravity transitions (see [PlayerMovement.cs](Assets/Scripts/Player/PlayerMovement.cs)).
- **Interactive Objects**: Includes doors that open outward or inward based on player relative orientation (see [TriggerDoor.cs](Assets/Scripts/Environment/TriggerDoor.cs)), and choppable trees that transition into broken logs upon death (see [ChoppableTree.cs](Assets/Scripts/Environment/ChoppableTree.cs)).
- **Tree Management**: Employs proximity triggers to disable non-visible tree scripts for performance (see [TreeManager.cs](Assets/Scripts/Environment/TreeManager.cs)).

---

## 📁 Repository Structure

The repository follows a structured Unity project layout to keep gameplay systems organized and maintainable:

```
Assets/
├── Data/             # ScriptableObject runtime assets and metadata
├── MainMenu/         # Main menu fonts, UI assets, and backgrounds
├── Prefabs/          # Placed game world assets, items, and UI prefabs
├── Resources/        # Dynamic prefabs loaded procedurally via code
├── Scenes/           # Main game and menu scenes
├── Scripts/          # Core C# gameplay scripts
│   ├── AI/           # State Machine scripts and base movement logic
│   ├── BuildSystem/  # Placement and ghost structure controllers
│   ├── Data/         # Serialized data definitions
│   ├── Editor/       # Custom editor scripts and utilities
│   ├── Environment/  # Day/night loops, doors, trees, and water areas
│   ├── Inventory/    # Item inventory and crafting systems
│   ├── Managers/     # Audio, time, save, and sleep singletons
│   ├── Player/       # Movement, selection raycasting, and camera logic
│   ├── UI/           # UI bars, load/save slots, and status indicators
│   └── Utilities/    # Visual gizmos and billboarding scripts
├── Sounds/           # Walk sounds, pain sounds, and death sounds
├── Terrain/          # Heightmap terrain mesh assets
└── ThirdParty/       # Select lightweight external scripts (e.g., QuickOutline)
```

---

## ⚖️ Third-Party Assets & Repository Hygiene

To keep the repository lightweight (significantly reducing repository size) and to respect software licensing guidelines, all heavy binary art packages (such as 3D environment models, character meshes, and heavy audio loops) have been removed.

### Retained Assets
- **QuickOutline** ([ThirdParty/QuickOutline](Assets/ThirdParty/QuickOutline)): Retained because outline scripts are actively referenced by prefabs (`BedModel`, `CampfireModel`, `StorageBoxModel`) and compile-time code dependencies.
- **MainMenu UI Assets** ([MainMenu](Assets/MainMenu)): Font files and simple UI textures required to prevent TextMeshPro elements and menu views from breaking.

### Removed Assets
Decorative visual packages (e.g. *Adventure Character*, *Viking Village*, *Hovl Studio*, *Animal Pack Deluxe*) have been removed from the repository. External asset references in prefabs may show missing materials or mesh filters inside the Unity Inspector, as visual assets have been excluded to keep the repository lightweight.

---

## ⚙️ Compilation & Setup

1. **Prerequisites**: Unity 2022.3 LTS (or later) and Universal Render Pipeline (URP).
2. **Cloning**: Clone the repository to your local drive.
3. **Open Project**: Launch Unity Hub, select **Add Project**, and point it to this directory.
4. **Build Settings**: Add `Scenes/MainMenu.unity` and `Scenes/SampleScene.unity` to the Unity Build Settings.
5. **Play**: Open `MainMenu.unity` and press Play in the Editor to test the game loop.

---

## 📝 License
This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
