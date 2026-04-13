# GeoMemory AR - Architecture Documentation

## System Overview

GeoMemory AR is a modular Unity application that enables users to place and retrieve digital content at real-world locations using AR and GPS.

## Architecture Layers

```
┌─────────────────────────────────────┐
│         UI Layer                    │
│  (UIController.cs)                  │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│         AR Layer                    │
│  (ARPlacementController.cs)         │
│  (ARContentRenderer.cs)             │
│  (ReticleController.cs)             │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│         Data Layer                  │
│  (SaveLoadManager.cs)               │
│  (LocationManager.cs)               │
│  (ContentData.cs)                   │
└─────────────────────────────────────┘
```

## Core Components

### 1. Data Layer

**ContentData.cs**
- Defines data structures for AR content
- Serializable classes for JSON persistence
- Content types: image, text, model
- Stores position, rotation, GPS coordinates

**SaveLoadManager.cs**
- Singleton pattern for global access
- Handles JSON serialization/deserialization
- Manages local file storage
- Path: Application.persistentDataPath/geomemory_data.json

**LocationManager.cs**
- Singleton pattern for GPS management
- Initializes Unity location services
- Calculates distance between GPS coordinates (Haversine formula)
- Filters content within 50m radius
- Updates location every 2 seconds

### 2. AR Layer

**ARPlacementController.cs**
- Manages AR session and plane detection
- Handles raycast for touch input
- Controls placement mode (enter/exit)
- Instantiates content prefabs
- Loads and displays saved content

**ARContentRenderer.cs**
- Renders different content types
- Initializes content based on type
- Handles image textures, text display, 3D models
- Attached to each content prefab

**ReticleController.cs**
- Visual indicator for placement position
- Rotates and pulses for visibility
- Shows where content will be placed

### 3. UI Layer

**UIController.cs**
- Main UI orchestrator
- Manages button interactions
- Controls panel visibility
- Handles content type selection
- Displays status messages
- Bridges UI and AR layers

## Data Flow

### Content Placement Flow

```
1. User taps "Add Content"
   ↓
2. UIController shows content selection panel
   ↓
3. User selects content type (image/text/model)
   ↓
4. UIController creates ContentPayload
   ↓
5. ARPlacementController enters placement mode
   ↓
6. User taps on AR plane
   ↓
7. ARPlacementController instantiates prefab
   ↓
8. ARContentRenderer initializes content
   ↓
9. ContentData created with GPS + position
   ↓
10. SaveLoadManager saves to JSON
```

### Content Retrieval Flow

```
1. User taps "View Nearby Objects"
   ↓
2. LocationManager gets current GPS
   ↓
3. LocationManager filters saved content (50m radius)
   ↓
4. UIController starts AR session
   ↓
5. ARPlacementController loads content list
   ↓
6. For each content:
   - Instantiate prefab at saved position
   - ARContentRenderer initializes with saved data
   ↓
7. Content visible in AR
```

## Key Design Patterns

### Singleton Pattern
- LocationManager
- SaveLoadManager
- Ensures single instance across scenes
- Global access point

### Component Pattern
- ARContentRenderer attached to prefabs
- Modular content rendering
- Easy to extend with new content types

### MVC-like Structure
- Model: ContentData, SaveLoadManager
- View: UI elements, AR content
- Controller: UIController, ARPlacementController

## Content Types

### Image Content
- Quad mesh with texture
- Placeholder texture generation
- Future: Load from device gallery

### Text Content
- TextMeshPro component
- User-entered text
- Configurable font size and alignment

### 3D Model Content
- Container for model prefabs
- Future: GLB/GLTF loading
- Currently uses placeholder

## Storage Format

```json
{
  "contents": [
    {
      "id": "guid-string",
      "type": "text",
      "latitude": 17.385044,
      "longitude": 78.486671,
      "position": {
        "x": 0.5,
        "y": 0.0,
        "z": -1.5
      },
      "rotation": {
        "x": 0.0,
        "y": 45.0,
        "z": 0.0
      },
      "content": {
        "text": "Hello AR World",
        "imagePath": "",
        "modelName": ""
      }
    }
  ]
}
```

## GPS Distance Calculation

Uses Haversine formula for accuracy:
```
a = sin²(Δlat/2) + cos(lat1) × cos(lat2) × sin²(Δlon/2)
c = 2 × atan2(√a, √(1−a))
distance = R × c
```
Where R = 6,371,000 meters (Earth radius)

## AR Coordinate System

- AR Session Origin is the anchor point
- Content positions are relative to origin
- GPS coordinates stored separately
- Position drift expected due to GPS accuracy

## Limitations & Considerations

1. **GPS Accuracy**: ±5-10 meters typical
2. **AR Drift**: Content may shift slightly
3. **Single User**: No cloud sync
4. **Local Storage**: Limited by device
5. **Plane Detection**: Requires textured surfaces

## Future Enhancements

### Phase 2: Cloud Integration
- Backend API for multi-user support
- Cloud Anchors for better persistence
- User authentication
- Content sharing

### Phase 3: Advanced Features
- Image recognition
- Spatial audio
- Content categories/filtering
- Social features
- Analytics

### Phase 4: Optimization
- Occlusion
- Better GPS/AR fusion
- Content streaming
- Offline mode improvements

## Testing Strategy

1. **Unit Tests**: Data serialization, GPS calculations
2. **Integration Tests**: Save/load workflows
3. **Device Tests**: AR functionality, GPS accuracy
4. **User Tests**: Placement accuracy, retrieval success

## Performance Considerations

- Lazy loading of content
- Proximity-based filtering (50m)
- Efficient JSON serialization
- Minimal AR plane updates when not placing
- Reticle only active in placement mode

## Security Considerations

- Local storage only (no network exposure)
- No PII collected
- Camera/location permissions required
- Content stored in app sandbox

## Modularity for Cloud Migration

The architecture is designed for easy cloud migration:

1. **SaveLoadManager** → Replace with API calls
2. **LocationManager** → Add cloud anchor support
3. **ContentData** → Add user ID, timestamps
4. **ARPlacementController** → Integrate Cloud Anchors API

All business logic remains the same, only data layer changes.
