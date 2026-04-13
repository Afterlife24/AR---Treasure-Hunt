# Quick Start - Run on Mobile Device

## For Android

### Prerequisites
1. Android phone with ARCore support (check: https://developers.google.com/ar/devices)
2. USB cable to connect phone to computer
3. Unity 2022.3 LTS installed

### Steps to Run on Android Phone

**1. Prepare Your Phone**
```
- Go to Settings > About Phone
- Tap "Build Number" 7 times (enables Developer Mode)
- Go to Settings > Developer Options
- Enable "USB Debugging"
- Connect phone to computer via USB
- Allow USB debugging when prompted on phone
```

**2. Open Project in Unity**
```
- Open Unity Hub
- Click "Add" > Select this project folder
- Click on project to open it
- Wait for packages to install (5-10 minutes first time)
```

**3. Configure Build Settings**
```
- File > Build Settings
- Select "Android"
- Click "Switch Platform" (wait for it to finish)
- Click "Player Settings"
  
In Player Settings:
- Other Settings > Package Name: com.yourname.geomemoryar
- Other Settings > Minimum API Level: Android 7.0 (API 24)
- Other Settings > Scripting Backend: IL2CPP
- Other Settings > Target Architectures: Check ARM64
- Other Settings > Graphics APIs: Remove Vulkan, keep OpenGLES3
```

**4. Enable XR**
```
- Edit > Project Settings > XR Plug-in Management
- Click "Install XR Plugin Management" (if needed)
- Under Android tab, check "ARCore"
```

**5. Setup Scene (One-Time)**

You need to create the scene manually:

**a. Create New Scene:**
- File > New Scene > Basic (Built-in Render Pipeline)
- Delete the default Main Camera

**b. Add AR Components:**
- GameObject > XR > AR Session
- GameObject > XR > AR Session Origin (includes AR Camera)
- Select "AR Session Origin" in Hierarchy
- Add Component > AR Plane Manager
- Add Component > AR Raycast Manager

**c. Create Reticle Prefab:**
- GameObject > 3D Object > Quad
- Rename to "Reticle"
- Transform: Position (0,0,0), Rotation (90,0,0), Scale (0.2,0.2,0.2)
- Add Component > Reticle Controller (the script)
- Create material: Assets > Create > Material, name it "ReticleMat"
- Set material color to semi-transparent (Alpha ~0.5)
- Drag material to Reticle
- Drag Reticle to Assets/Prefabs folder (creates prefab)
- Delete Reticle from scene

**d. Create Content Prefabs:**

Image Content:
- GameObject > 3D Object > Quad, rename "ImageContent"
- Transform: Rotation (90,0,0), Scale (0.5,0.5,0.5)
- Add Component > AR Content Renderer
- In Inspector, expand "Content Components"
- Drag the Quad's Mesh Renderer to "Image Renderer" field
- Drag to Assets/Prefabs folder
- Delete from scene

Text Content:
- GameObject > Create Empty, rename "TextContent"
- Right-click TextContent > 3D Object > Text - TextMeshPro
- If prompted, import TMP Essentials
- Select TextContent (parent)
- Add Component > AR Content Renderer
- Drag the TextMeshPro component to "Text Mesh" field
- Drag to Assets/Prefabs folder
- Delete from scene

Model Content:
- GameObject > Create Empty, rename "ModelContent"
- Right-click ModelContent > 3D Object > Cube (as placeholder)
- Scale cube to (0.3,0.3,0.3)
- Select ModelContent (parent)
- Add Component > AR Content Renderer
- Drag the Cube to "Model Container" field
- Drag to Assets/Prefabs folder
- Delete from scene

**e. Setup AR Controller:**
- GameObject > Create Empty, rename "ARController"
- Add Component > AR Placement Controller
- In Inspector, assign:
  - Raycast Manager: Drag "AR Session Origin" from Hierarchy
  - Plane Manager: Drag "AR Session Origin" from Hierarchy
  - Reticle Prefab: Drag from Assets/Prefabs/Reticle
  - Image Content Prefab: Drag from Assets/Prefabs/ImageContent
  - Text Content Prefab: Drag from Assets/Prefabs/TextContent
  - Model Content Prefab: Drag from Assets/Prefabs/ModelContent

**f. Create UI:**
- GameObject > UI > Canvas
- Select Canvas:
  - Canvas Scaler > UI Scale Mode: Scale With Screen Size
  - Reference Resolution: 1080 x 1920

Main Buttons (at bottom):
- Right-click Canvas > UI > Button - TextMeshPro
- Rename to "StartARButton", position at bottom
- Change text to "Start AR"
- Duplicate twice, rename to "AddContentButton" and "ViewNearbyButton"
- Change text to "Add Content" and "View Nearby"
- Position them in a row at bottom

Content Selection Panel:
- Right-click Canvas > UI > Panel, rename "ContentSelectionPanel"
- Set to center of screen
- Add 4 buttons inside: "AddImageButton", "AddTextButton", "AddModelButton", "CancelButton"
- Set text: "Add Image", "Add Text", "Add 3D Model", "Cancel"
- In Inspector, uncheck the panel to make it inactive by default

Text Input Panel:
- Right-click Canvas > UI > Panel, rename "TextInputPanel"
- Add InputField - TextMeshPro, rename "TextInputField"
- Add 2 buttons: "ConfirmTextButton", "CancelTextButton"
- Set text: "Confirm", "Cancel"
- Uncheck panel to make inactive

Status Text:
- Right-click Canvas > UI > Text - TextMeshPro
- Rename "StatusText"
- Position at top center
- Set text: "Ready"

**g. Setup UI Controller:**
- GameObject > Create Empty, rename "UIManager"
- Add Component > UI Controller
- In Inspector, assign all the UI elements you just created:
  - Drag each button, panel, input field, and text
  - Drag ARController to "Placement Controller" field
  - Drag "AR Session Origin" to "AR Session" field

**h. Save Scene:**
- File > Save As
- Save to Assets/Scenes/MainScene.unity

**6. Build and Run**
```
- Make sure phone is connected and USB debugging is on
- File > Build Settings
- Click "Refresh" to see your connected device
- Select your device from "Run Device" dropdown
- Click "Build And Run"
- Choose location to save APK
- Wait for build (5-15 minutes first time)
- App will auto-install and launch on your phone
```

**7. Grant Permissions**
```
When app opens on phone:
- Allow Camera permission
- Allow Location permission
```

**8. Use the App**
```
1. Tap "Start AR"
2. Point camera at floor/table and move phone slowly
3. You'll see planes detected (usually shows as grid)
4. Tap "Add Content" > "Add Text"
5. Type something like "Hello AR"
6. Tap "Confirm"
7. Tap on a detected plane to place the text
8. Walk around to see it in 3D space
9. Close app
10. Walk to a different location (or wait a bit)
11. Open app again
12. Tap "View Nearby Objects"
13. Your text should appear if you're within 50 meters
```

---

## For iOS (Optional)

### Prerequisites
1. iPhone 6S or newer with iOS 11+
2. Mac computer with Xcode installed
3. Apple Developer account (free or paid)

### Steps to Run on iPhone

**1. Configure Build Settings**
```
- File > Build Settings
- Select "iOS"
- Click "Switch Platform"
- Player Settings:
  - Bundle Identifier: com.yourname.geomemoryar
  - Camera Usage Description: "Required for AR camera"
  - Location Usage Description: "Required to save location"
  - Target minimum iOS Version: 11.0
```

**2. Enable XR**
```
- Edit > Project Settings > XR Plug-in Management
- Under iOS tab, check "ARKit"
```

**3. Build**
```
- File > Build Settings > Build
- Choose folder for Xcode project
- Wait for build
- Open generated Xcode project
- Connect iPhone
- Select your device in Xcode
- Click Run (Play button)
- Sign with your Apple ID if needed
- Trust developer on iPhone (Settings > General > Device Management)
```

---

## Troubleshooting

**"ARCore not supported"**
- Check if your phone supports ARCore: https://developers.google.com/ar/devices
- Update Google Play Services for AR

**"No planes detected"**
- Ensure good lighting
- Point at textured surfaces (not blank walls)
- Move phone slowly in circular motion

**"Location not working"**
- Go outside for better GPS signal
- Enable Location Services in phone settings
- Grant location permission to app

**"App crashes on start"**
- Check Logcat in Unity (Window > Analysis > Android Logcat)
- Ensure ARM64 architecture is enabled
- Verify ARCore is checked in XR Plug-in Management

**"Can't see device in Unity"**
- Reconnect USB cable
- Disable and re-enable USB debugging
- Try different USB port
- Install phone manufacturer's USB drivers

**Build errors:**
- Update Android SDK/NDK in Unity Hub
- Clear build cache: Delete Library folder, reopen project
- Ensure Java JDK is installed

---

## Testing Without Moving

For testing without walking around:

1. Place content at current location
2. In Unity, you can modify GPS coordinates in saved JSON file:
   - Find file: `C:\Users\YourName\AppData\LocalLow\YourCompany\GeoMemoryAR\geomemory_data.json` (Windows)
   - Or on Android: Use Device File Explorer in Android Studio
3. Change latitude/longitude slightly
4. Reopen app and test "View Nearby"

---

## Quick Reference

**Build to Android:**
```
File > Build Settings > Android > Build And Run
```

**View Logs:**
```
Window > Analysis > Android Logcat (install package if needed)
```

**Clear Data:**
```
On phone: Settings > Apps > GeoMemory AR > Storage > Clear Data
```

**Rebuild:**
```
File > Build Settings > Build And Run (overwrites previous)
```
