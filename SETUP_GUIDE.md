# GeoMemory AR - Setup Guide

## Prerequisites

1. Unity 2022.3 LTS or later
2. Android Build Support module installed
3. Android device with ARCore support
4. USB debugging enabled on device

## Step-by-Step Setup

### 1. Install Required Packages

Open Unity Package Manager (Window > Package Manager) and install:

- AR Foundation (5.1.0+)
- ARCore XR Plugin (5.1.0+) for Android
- ARKit XR Plugin (5.1.0+) for iOS (optional)
- TextMeshPro (if not already installed)

### 2. Configure Build Settings

1. Go to File > Build Settings
2. Switch platform to Android
3. Click "Player Settings"
4. Configure the following:

**Player Settings:**
- Company Name: Your company name
- Product Name: GeoMemory AR
- Package Name: com.yourcompany.geomemoryar
- Minimum API Level: Android 7.0 (API Level 24)
- Target API Level: Automatic (highest installed)

**XR Plug-in Management:**
- Install XR Plugin Management
- Enable ARCore under Android tab

**Other Settings:**
- Graphics APIs: Remove Vulkan, keep OpenGLES3
- Scripting Backend: IL2CPP
- Target Architectures: ARM64 (required for ARCore)

### 3. Scene Setup

Create a new scene or modify MainScene:

1. **Delete Main Camera** (AR Camera will replace it)

2. **Add AR Session:**
   - GameObject > XR > AR Session

3. **Add AR Session Origin:**
   - GameObject > XR > AR Session Origin
   - This includes AR Camera automatically

4. **Add AR Plane Manager:**
   - Select AR Session Origin
   - Add Component > AR Plane Manager
   - Set Plane Prefab (create a simple plane prefab with material)

5. **Add AR Raycast Manager:**
   - Select AR Session Origin
   - Add Component > AR Raycast Manager

6. **Add ARPlacementController:**
   - Create empty GameObject named "ARController"
   - Add Component > ARPlacementController script
   - Assign references:
     - AR Raycast Manager
     - AR Plane Manager
     - Reticle Prefab
     - Content Prefabs (Image, Text, Model)

### 4. Create Prefabs

**Reticle Prefab:**
```
1. Create Quad (GameObject > 3D Object > Quad)
2. Scale to (0.2, 0.2, 0.2)
3. Rotate X: 90
4. Add ReticleController script
5. Create material with semi-transparent texture
6. Save as Prefab: Assets/Prefabs/Reticle.prefab
```

**Image Content Prefab:**
```
1. Create Quad
2. Scale to (0.5, 0.5, 0.5)
3. Rotate X: 90
4. Add ARContentRenderer script
5. Assign MeshRenderer to imageRenderer field
6. Save as Prefab: Assets/Prefabs/ImageContent.prefab
```

**Text Content Prefab:**
```
1. Create Empty GameObject
2. Add TextMeshPro - Text component
3. Add ARContentRenderer script
4. Assign TextMeshPro to textMesh field
5. Save as Prefab: Assets/Prefabs/TextContent.prefab
```

**Model Content Prefab:**
```
1. Create Empty GameObject
2. Add child object (cube or your 3D model)
3. Add ARContentRenderer script
4. Assign child as modelContainer
5. Save as Prefab: Assets/Prefabs/ModelContent.prefab
```

### 5. UI Setup

1. **Create Canvas:**
   - GameObject > UI > Canvas
   - Canvas Scaler: Scale with Screen Size
   - Reference Resolution: 1080 x 1920

2. **Add Main Buttons:**
   - Create 3 buttons: "Start AR", "Add Content", "View Nearby"
   - Position at bottom of screen

3. **Create Content Selection Panel:**
   - Create Panel (child of Canvas)
   - Add 3 buttons: "Add Image", "Add Text", "Add 3D Model"
   - Add "Cancel" button
   - Set inactive by default

4. **Create Text Input Panel:**
   - Create Panel
   - Add TMP Input Field
   - Add "Confirm" and "Cancel" buttons
   - Set inactive by default

5. **Add Status Text:**
   - Create TextMeshPro text at top of screen

6. **Add UIController:**
   - Create empty GameObject named "UIManager"
   - Add UIController script
   - Assign all UI references

### 6. Configure Managers

1. **Create Managers GameObject:**
   - Create empty GameObject named "Managers"
   - LocationManager and SaveLoadManager will auto-create

2. **Link Everything:**
   - UIController needs reference to ARPlacementController
   - Ensure all prefab references are assigned

### 7. Build and Deploy

1. Connect Android device via USB
2. Enable USB debugging on device
3. File > Build Settings > Build and Run
4. Grant camera and location permissions when prompted

## Testing

1. Open app on device
2. Grant permissions
3. Tap "Start AR"
4. Move device to detect planes
5. Tap "Add Content" > "Add Text"
6. Enter text and confirm
7. Tap on detected plane to place
8. Close app
9. Reopen and tap "View Nearby Objects"
10. Content should reappear in AR

## Troubleshooting

**AR not starting:**
- Check ARCore is installed on device
- Verify XR Plugin Management is configured
- Check camera permissions

**Location not working:**
- Grant location permissions
- Test outdoors for better GPS signal
- Check Android location services are enabled

**Content not saving:**
- Check Application.persistentDataPath is accessible
- Look for errors in Logcat

**Planes not detecting:**
- Ensure good lighting
- Move device slowly
- Point at textured surfaces

## File Structure

```
Assets/
├── Plugins/
│   └── Android/
│       └── AndroidManifest.xml
├── Prefabs/
│   ├── Reticle.prefab
│   ├── ImageContent.prefab
│   ├── TextContent.prefab
│   └── ModelContent.prefab
├── Scenes/
│   └── MainScene.unity
└── Scripts/
    ├── AR/
    │   ├── ARContentRenderer.cs
    │   ├── ARPlacementController.cs
    │   └── ReticleController.cs
    ├── Data/
    │   ├── ContentData.cs
    │   ├── LocationManager.cs
    │   └── SaveLoadManager.cs
    └── UI/
        └── UIController.cs
```

## Next Steps

- Add image picker for real images
- Implement 3D model loading (GLB/GLTF)
- Add content editing/deletion
- Improve GPS accuracy with compass
- Add visual feedback for nearby content
- Implement content categories/tags
