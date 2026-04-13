# Complete Beginner's Guide to GeoMemory AR

## What is This?

This is a **Unity** mobile app project (not React Native, not web). Unity is a game engine used to build 3D apps, games, and AR/VR experiences.

**What you're building:** An AR app where you can place virtual objects (text, images, 3D models) in the real world using your phone's camera, and see them again when you return to that location.

---

## Part 1: Install Required Software (First Time Only)

### Step 1: Install Unity Hub (30 minutes)

**What is Unity Hub?** It's like a launcher that manages Unity versions and projects.

1. **Download Unity Hub:**
   - Go to: https://unity.com/download
   - Click "Download Unity Hub"
   - Run the installer
   - Follow the installation wizard

2. **Create Unity Account:**
   - Open Unity Hub
   - Click "Sign In" (top right)
   - Create a free account
   - Activate free Personal license

### Step 2: Install Unity Editor (45 minutes)

1. **In Unity Hub:**
   - Click "Installs" tab (left side)
   - Click "Install Editor" button
   - Select "Unity 2022.3 LTS" (Long Term Support)

2. **Add Modules (IMPORTANT):**
   - Check these boxes:
     - ✅ **Android Build Support**
       - ✅ Android SDK & NDK Tools
       - ✅ OpenJDK
     - ✅ **iOS Build Support** (if you have a Mac)
   - Click "Install"
   - Wait 30-45 minutes (downloads ~5GB)

### Step 3: Install Android Studio (Optional but Recommended)

**Why?** To see your phone in Unity and view logs.

1. Download from: https://developer.android.com/studio
2. Install with default settings
3. Open Android Studio
4. Go to: Tools > SDK Manager
5. Install latest Android SDK

---

## Part 2: Prepare Your Android Phone (10 minutes)

### Enable Developer Mode:

1. **Open Settings** on your phone
2. Go to **About Phone**
3. Find **Build Number**
4. **Tap it 7 times** (you'll see "You are now a developer!")

### Enable USB Debugging:

1. Go back to **Settings**
2. Find **Developer Options** (usually in System or Advanced)
3. Turn on **USB Debugging**
4. Turn on **Install via USB** (if available)

### Check ARCore Support:

1. Open **Google Play Store**
2. Search for **"Google Play Services for AR"**
3. If it shows "Installed" or "Update" → Your phone supports AR ✅
4. If it says "Not compatible" → Your phone doesn't support AR ❌
5. Check compatibility: https://developers.google.com/ar/devices

---

## Part 3: Open the Project in Unity (15 minutes)

### Step 1: Add Project to Unity Hub

1. **Open Unity Hub**
2. Click **"Projects"** tab (left side)
3. Click **"Add"** button (top right)
4. Navigate to the folder where you saved this project
5. Select the folder (the one containing "Assets", "Packages" folders)
6. Click **"Select Folder"**

### Step 2: Open the Project

1. Click on the project name in Unity Hub
2. Unity Editor will open (takes 5-10 minutes first time)
3. You'll see a message: "Installing packages..."
4. **Wait for it to finish** (progress bar at bottom right)
5. When done, you'll see the Unity Editor interface

### Understanding Unity Editor Interface:

```
┌─────────────────────────────────────────────────┐
│  Menu Bar (File, Edit, Assets, GameObject...)  │
├──────────┬──────────────────────┬───────────────┤
│          │                      │               │
│ Hierarchy│     Scene View       │   Inspector   │
│  (Left)  │     (Center)         │   (Right)     │
│          │                      │               │
│  Lists   │  Visual editor where │  Properties   │
│  all     │  you see and arrange │  of selected  │
│  objects │  objects in 3D space │  object       │
│  in      │                      │               │
│  scene   │                      │               │
│          │                      │               │
├──────────┴──────────────────────┴───────────────┤
│              Project (Bottom)                   │
│         Shows all files and folders             │
└─────────────────────────────────────────────────┘
```

---

## Part 4: Setup the Scene (45 minutes)

**What is a Scene?** Think of it like a "page" or "screen" in your app. We need to build the AR scene.

### Step 1: Create a New Scene

1. In Unity, go to **File > New Scene**
2. Select **"Basic (Built-in Render Pipeline)"**
3. Click **"Create"**
4. You'll see a scene with a Main Camera and Directional Light

### Step 2: Delete the Default Camera

1. In **Hierarchy** (left panel), find **"Main Camera"**
2. Right-click it → **Delete**
3. (We'll use AR Camera instead)

### Step 3: Add AR Components

**Add AR Session:**
1. Top menu: **GameObject > XR > AR Session**
2. You'll see "AR Session" appear in Hierarchy

**Add AR Session Origin:**
1. Top menu: **GameObject > XR > AR Session Origin**
2. Expand it (click the arrow) - you'll see "AR Camera" inside
3. This is your AR camera!

**Add AR Plane Manager:**
1. Click on **"AR Session Origin"** in Hierarchy
2. In **Inspector** (right panel), click **"Add Component"** button
3. Type: **"AR Plane Manager"**
4. Click it to add

**Add AR Raycast Manager:**
1. Still on "AR Session Origin"
2. Click **"Add Component"** again
3. Type: **"AR Raycast Manager"**
4. Click it to add

### Step 4: Create Prefabs Folder

**What is a Prefab?** A reusable template for objects.

1. In **Project** panel (bottom), find **Assets** folder
2. Right-click in empty space → **Create > Folder**
3. Name it: **"Prefabs"**

### Step 5: Create Reticle Prefab

**What is a Reticle?** The visual indicator showing where you'll place objects.

1. **Create the object:**
   - Top menu: **GameObject > 3D Object > Quad**
   - It appears in Hierarchy as "Quad"
   - Rename it: Right-click → Rename → type **"Reticle"**

2. **Position it:**
   - Select "Reticle" in Hierarchy
   - In Inspector, find **Transform** section
   - Set these values:
     - Position: X=0, Y=0, Z=0
     - Rotation: X=90, Y=0, Z=0
     - Scale: X=0.2, Y=0.2, Z=0.2

3. **Add the script:**
   - Click **"Add Component"**
   - Type: **"Reticle Controller"**
   - Click it (it's the script we created)

4. **Create a material:**
   - In Project panel, right-click → **Create > Material**
   - Name it: **"ReticleMat"**
   - Click on it
   - In Inspector, find **"Albedo"** color
   - Click the color box, choose a bright color (like cyan)
   - Set **Alpha** to about 128 (semi-transparent)

5. **Apply material:**
   - Drag **"ReticleMat"** from Project panel
   - Drop it onto **"Reticle"** in Scene view

6. **Save as Prefab:**
   - Drag **"Reticle"** from Hierarchy
   - Drop it into **Assets/Prefabs** folder in Project panel
   - Now delete "Reticle" from Hierarchy (right-click > Delete)

### Step 6: Create Image Content Prefab

1. **Create:**
   - GameObject > 3D Object > Quad
   - Rename to: **"ImageContent"**

2. **Transform:**
   - Rotation: X=90, Y=0, Z=0
   - Scale: X=0.5, Y=0.5, Z=0.5

3. **Add script:**
   - Add Component > **"AR Content Renderer"**

4. **Link the renderer:**
   - In Inspector, find "AR Content Renderer" component
   - Find "Image Renderer" field (it's empty)
   - Look for "Mesh Renderer" component on same object
   - Drag the **"Mesh Renderer"** component into **"Image Renderer"** field

5. **Save as Prefab:**
   - Drag to Assets/Prefabs folder
   - Delete from Hierarchy

### Step 7: Create Text Content Prefab

1. **Create empty object:**
   - GameObject > Create Empty
   - Rename to: **"TextContent"**

2. **Add TextMeshPro:**
   - Right-click "TextContent" in Hierarchy
   - 3D Object > **Text - TextMeshPro**
   - If popup appears: Click **"Import TMP Essentials"**, wait for it to finish

3. **Add script to parent:**
   - Select **"TextContent"** (the parent, not the text child)
   - Add Component > **"AR Content Renderer"**

4. **Link the text:**
   - Find the TextMeshPro component (on the child object)
   - Drag it to the **"Text Mesh"** field in AR Content Renderer

5. **Save as Prefab:**
   - Drag "TextContent" to Assets/Prefabs
   - Delete from Hierarchy

### Step 8: Create Model Content Prefab

1. **Create:**
   - GameObject > Create Empty
   - Rename to: **"ModelContent"**

2. **Add a placeholder model:**
   - Right-click "ModelContent"
   - 3D Object > **Cube**
   - Select the Cube
   - Scale: X=0.3, Y=0.3, Z=0.3

3. **Add script to parent:**
   - Select **"ModelContent"** (parent)
   - Add Component > **"AR Content Renderer"**

4. **Link the model:**
   - Drag the **Cube** (child) to **"Model Container"** field

5. **Save as Prefab:**
   - Drag to Assets/Prefabs
   - Delete from Hierarchy

### Step 9: Setup AR Controller

1. **Create empty object:**
   - GameObject > Create Empty
   - Rename to: **"ARController"**

2. **Add script:**
   - Add Component > **"AR Placement Controller"**

3. **Assign references:**
   - In Inspector, you'll see empty fields:
   
   **Raycast Manager:**
   - Drag **"AR Session Origin"** from Hierarchy into this field
   
   **Plane Manager:**
   - Drag **"AR Session Origin"** again
   
   **Reticle Prefab:**
   - From Project panel, drag **Assets/Prefabs/Reticle** into this field
   
   **Image Content Prefab:**
   - Drag **Assets/Prefabs/ImageContent**
   
   **Text Content Prefab:**
   - Drag **Assets/Prefabs/TextContent**
   
   **Model Content Prefab:**
   - Drag **Assets/Prefabs/ModelContent**

### Step 10: Create UI

**Create Canvas:**
1. GameObject > UI > **Canvas**
2. Select Canvas in Hierarchy
3. In Inspector, find **Canvas Scaler** component
4. Change **UI Scale Mode** to: **"Scale With Screen Size"**
5. Reference Resolution: X=1080, Y=1920

**Create Main Buttons:**
1. Right-click Canvas > UI > **Button - TextMeshPro**
2. Rename to: **"StartARButton"**
3. Expand it, select "Text (TMP)" child
4. In Inspector, change text to: **"Start AR"**
5. Select the button again, in **Rect Transform**:
   - Anchor Presets: Click the square icon, hold Alt+Shift, click bottom-center
   - Pos Y: 150
6. Duplicate button twice (Ctrl+D or Cmd+D)
7. Rename copies to: **"AddContentButton"** and **"ViewNearbyButton"**
8. Change their text to: **"Add Content"** and **"View Nearby"**
9. Position them next to each other at bottom

**Create Content Selection Panel:**
1. Right-click Canvas > UI > **Panel**
2. Rename to: **"ContentSelectionPanel"**
3. In Rect Transform, set to center of screen
4. Add 4 buttons inside it (right-click panel > UI > Button):
   - **"AddImageButton"** (text: "Add Image")
   - **"AddTextButton"** (text: "Add Text")
   - **"AddModelButton"** (text: "Add 3D Model")
   - **"CancelButton"** (text: "Cancel")
5. Arrange them vertically
6. **IMPORTANT:** Uncheck the checkbox next to "ContentSelectionPanel" name in Inspector (makes it inactive)

**Create Text Input Panel:**
1. Right-click Canvas > UI > **Panel**
2. Rename to: **"TextInputPanel"**
3. Add inside it:
   - Right-click panel > UI > **Input Field - TextMeshPro**
   - Rename to: **"TextInputField"**
   - Add 2 buttons: **"ConfirmTextButton"** and **"CancelTextButton"**
4. **IMPORTANT:** Uncheck "TextInputPanel" to make it inactive

**Create Status Text:**
1. Right-click Canvas > UI > **Text - TextMeshPro**
2. Rename to: **"StatusText"**
3. Position at top center
4. Change text to: **"Ready"**
5. Increase font size to 24

### Step 11: Setup UI Controller

1. **Create empty object:**
   - GameObject > Create Empty
   - Rename to: **"UIManager"**

2. **Add script:**
   - Add Component > **"UI Controller"**

3. **Assign ALL UI references:**
   - This is tedious but important!
   - Drag each UI element from Hierarchy to matching field in Inspector:
     - Start AR Button → StartARButton
     - Add Content Button → AddContentButton
     - View Nearby Button → ViewNearbyButton
     - Content Selection Panel → ContentSelectionPanel
     - Add Image Button → AddImageButton
     - Add Text Button → AddTextButton
     - Add Model Button → AddModelButton
     - Cancel Button → CancelButton
     - Text Input Panel → TextInputPanel
     - Text Input Field → TextInputField
     - Confirm Text Button → ConfirmTextButton
     - Cancel Text Button → CancelTextButton
     - Status Text → StatusText
     - Placement Controller → ARController (from Hierarchy)
     - AR Session → AR Session Origin (from Hierarchy)

### Step 12: Save the Scene

1. **File > Save As**
2. Navigate to **Assets/Scenes** folder
3. Name it: **"MainScene"**
4. Click **Save**

---

## Part 5: Configure Build Settings (10 minutes)

### Step 1: Switch to Android

1. **File > Build Settings**
2. Select **"Android"** from platform list
3. Click **"Switch Platform"** (wait 5-10 minutes)

### Step 2: Add Scene to Build

1. In Build Settings window
2. Click **"Add Open Scenes"** button
3. You'll see "MainScene" in the list

### Step 3: Player Settings

1. Click **"Player Settings"** button
2. In Inspector, configure:

**Company Name:** Your name or company

**Product Name:** GeoMemory AR

**Other Settings section:**
- **Package Name:** com.yourname.geomemoryar (no spaces, lowercase)
- **Minimum API Level:** Android 7.0 'Nougat' (API Level 24)
- **Scripting Backend:** IL2CPP
- **Target Architectures:** Check **ARM64** (uncheck others)

**Graphics:**
- Find **Graphics APIs**
- If "Vulkan" is listed, select it and click the minus (-) button
- Keep only OpenGLES3

### Step 4: Enable ARCore

1. **Edit > Project Settings**
2. Click **"XR Plug-in Management"** (left sidebar)
3. If you see "Install XR Plugin Management", click it and wait
4. Click the **Android tab** (icon with Android robot)
5. Check the box: **✅ ARCore**

---

## Part 6: Build and Install to Phone (20 minutes)

### Step 1: Connect Your Phone

1. Connect phone to computer with USB cable
2. On phone, you'll see popup: **"Allow USB debugging?"**
3. Tap **"Allow"**

### Step 2: Verify Connection

1. In Unity: **File > Build Settings**
2. Click **"Refresh"** button (next to "Run Device")
3. Your phone model should appear in dropdown
4. Select it

### Step 3: Build and Run

1. Click **"Build And Run"** button
2. Choose where to save the APK file (e.g., Desktop)
3. Name it: **GeoMemoryAR.apk**
4. Click **"Save"**
5. **Wait 10-20 minutes** (first build is slow)
6. Progress bar shows at bottom of Unity

### Step 4: App Installs Automatically

- When build finishes, app auto-installs on your phone
- App will launch automatically
- If it doesn't launch, find "GeoMemory AR" icon and tap it

---

## Part 7: Use the App (The Fun Part!)

### First Launch:

1. **Grant Permissions:**
   - Popup: "Allow GeoMemory AR to take pictures and record video?"
   - Tap **"Allow"**
   - Popup: "Allow GeoMemory AR to access this device's location?"
   - Tap **"Allow"**

### Place Your First AR Content:

1. **Tap "Start AR"** button
2. Point camera at floor or table
3. **Move phone slowly** in circular motion
4. You'll see white dots/grid appear (these are detected planes)
5. **Tap "Add Content"** button
6. **Tap "Add Text"**
7. Type something like: **"Hello AR World!"**
8. **Tap "Confirm"**
9. You'll see a reticle (colored circle) on the plane
10. **Tap on the plane** where you want to place text
11. Text appears in 3D space!
12. **Walk around** - the text stays in place in the real world

### View Saved Content:

1. **Close the app** (swipe up, close it completely)
2. **Walk to a different spot** (or wait a minute)
3. **Open app again**
4. **Tap "View Nearby Objects"**
5. If you're within 50 meters of where you placed content, it will appear!

---

## Troubleshooting

### "ARCore not supported"
- Your phone doesn't support AR
- Check: https://developers.google.com/ar/devices

### "No planes detected"
- Need good lighting
- Point at textured surfaces (not blank walls)
- Move phone slowly

### "Can't see my phone in Unity"
- Reconnect USB cable
- Check USB debugging is on
- Try different USB port
- Install phone manufacturer's USB drivers

### Build errors
- Make sure ARM64 is checked
- Make sure ARCore is enabled in XR Plug-in Management
- Try: Edit > Preferences > External Tools > Regenerate project files

### App crashes
- Check Android version (need 7.0+)
- Update Google Play Services for AR
- Check Logcat: Window > Analysis > Android Logcat

---

## What You Built

You now have a working AR app that:
- ✅ Uses your phone's camera for AR
- ✅ Detects real-world surfaces
- ✅ Places virtual content (text, images, 3D models)
- ✅ Saves content with GPS location
- ✅ Shows content again when you return to that location
- ✅ Works completely offline (no internet needed)

---

## Next Steps

**Learn Unity Basics:**
- Unity Learn: https://learn.unity.com
- YouTube: "Unity Beginner Tutorial"

**Improve the App:**
- Add real images from phone gallery
- Load 3D models (GLB files)
- Add delete/edit features
- Improve UI design
- Add sound effects

**Share Your App:**
- Build APK and share with friends
- Upload to Google Play Store (need developer account)

---

## Summary of What Each File Does

**C# Scripts (the code):**
- `ContentData.cs` - Defines what data to save
- `SaveLoadManager.cs` - Saves/loads data to phone storage
- `LocationManager.cs` - Gets GPS location
- `ARPlacementController.cs` - Handles placing objects in AR
- `ARContentRenderer.cs` - Shows the content (text/image/model)
- `ReticleController.cs` - Shows placement indicator
- `UIController.cs` - Handles button clicks and UI

**Unity Concepts:**
- **Scene** - Like a screen/page in your app
- **GameObject** - Any object in the scene
- **Component** - Functionality attached to GameObjects
- **Prefab** - Reusable template
- **Inspector** - Shows properties of selected object
- **Hierarchy** - Lists all objects in scene
- **Project** - Shows all files

You did it! 🎉
