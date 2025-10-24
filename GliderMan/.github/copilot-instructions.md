# AI Assistant Instructions for Unity Game Project

## Project Overview
This is a 2D Unity game project featuring a player character with walking and flying mechanics. The game uses Unity's new Input System for controls and implements a state-based game flow.

## Key Architecture Components

### Game State Management
- `GameManager.cs` implements a singleton pattern for managing global game state
- Game states are defined in `GameManager.State` enum: `MainMenu`, `Playing`, `Flying`, `Paused`, `GameOver`
- Use `GameManager.Instance` to access the current state and state-checking methods
```csharp
if (GameManager.Instance.isFlying()) {
    // Handle flying state
}
```

### Player Controls
- Input system defined in `InputSystem_Actions.inputactions`
- Core movement controls:
  - WASD/Arrow keys for movement
  - Space for jump/fly
  - P for pause
- Control schemes support Keyboard/Mouse, Gamepad, and XR controllers

### Core Systems

#### Player Movement & Animation
- `Player.cs` handles movement, flying mechanics, and animation state
- RequireComponents: `Rigidbody2D`, `Animator`
- Key properties:
  - `normalGravity`: Default gravity scale
  - `flyingGravity`: Reduced gravity while flying
  - `boostAmount`: Flying boost force

#### Camera System
- `CameraFollow.cs` implements smooth camera following with constraints
- Key settings:
  - `offset`: Camera distance from player
  - `damping`: Smoothing factor
  - `minX`: Minimum X position constraint

## Common Development Tasks

### Adding New Game States
1. Add state to `GameManager.State` enum
2. Create corresponding state checks in `GameManager.cs`
3. Handle state transitions in relevant components

### Implementing Player Mechanics
1. Add input bindings in `InputSystem_Actions.inputactions`
2. Create corresponding fields/methods in `Player.cs`
3. Implement state-specific behavior in `Update()` or `FixedUpdate()`
4. Add animation states in Unity Editor

### Audio Integration
- Audio sources should be assigned via Unity Inspector
- Use `AudioSource.Play()` / `Stop()` in code
- Check `UpdateAudio()` in `Player.cs` for example implementation

## Project Conventions

### State Management
- Always use `GameManager.Instance` for state checks
- State transitions should be explicit and handled through `GameManager`
- Time scale modifications tied to state changes (e.g., `0f` for pause)

### Physics & Movement
- Use `FixedUpdate()` for physics-based movement
- Set gravity scales through `Rigidbody2D.gravityScale`
- Movement calculations should respect `Time.fixedDeltaTime`

### Animation
- Animation states defined in `Animator` component
- Use `animator.Play(stateName)` for transitions
- Track current animation state to prevent redundant transitions

## Key Files
- `/Assets/Scripts/GameManager.cs`: Core game state management
- `/Assets/Scripts/Player.cs`: Player mechanics and controls
- `/Assets/Scripts/CameraFollow.cs`: Camera system
- `/Assets/InputSystem_Actions.inputactions`: Input configuration