# GeoMemory AR (Local Version)

A Unity-based mobile AR application for placing and viewing digital content at real-world locations.

## Setup Instructions

1. **Unity Version**: Use Unity 2022.3 LTS or later
2. **Install Required Packages**:
   - AR Foundation (com.unity.xr.arfoundation)
   - ARCore XR Plugin (com.unity.xr.arcore) for Android
   - ARKit XR Plugin (com.unity.xr.arkit) for iOS (optional)

3. **Project Setup**:
   - Switch platform to Android or iOS
   - Enable GPS location permissions in Player Settings
   - Set minimum Android API level to 24+

4. **Scene Setup**:
   - Create new scene
   - Add AR Session GameObject
   - Add AR Session Origin with AR Camera
   - Add ARPlaneManager and ARRaycastManager components
   - Attach provided scripts

## Project Structure

```
Assets/
├── Scripts/
│   ├── AR/
│   │   ├── ARPlacementController.cs
│   │   ├── ReticleController.cs
│   │   └── ARContentRenderer.cs
│   ├── Data/
│   │   ├── ContentData.cs
│   │   ├── SaveLoadManager.cs
│   │   └── LocationManager.cs
│   └── UI/
│       └── UIController.cs
├── Prefabs/
│   ├── Reticle.prefab
│   ├── ImageContent.prefab
│   ├── TextContent.prefab
│   └── ModelContent.prefab
└── Scenes/
    └── MainScene.unity
```

## Usage

1. Open app and grant location permissions
2. Tap "Start AR" to begin AR session
3. Tap "Add Content" to place image/text/3D model
4. Content is saved locally with GPS coordinates
5. Return to location later and tap "View Nearby Objects" to see saved content

## Features

- AR plane detection
- Tap-to-place content
- Local GPS-based persistence
- Support for images, text, and 3D models
- 50-meter proximity detection
