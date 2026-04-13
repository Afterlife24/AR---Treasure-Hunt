# Cloud Anchors Quick Start

## What I've Done So Far

✅ **Code Updates:**
1. Added ARCore Extensions package to `Packages/manifest.json`
2. Created `CloudAnchorManager.cs` - Manages cloud anchor creation/resolution
3. Updated `ContentData.cs` - Added `cloudAnchorId` and `useCloudAnchor` fields
4. Updated `ARPlacementController.cs` - Uses cloud anchors when placing/loading content
5. Created setup documentation

## What You Need to Do

### Step 1: Google Cloud Setup (30 minutes)
Follow `CLOUD_ANCHORS_SETUP.md` to:
1. Create Google Cloud project
2. Enable ARCore API
3. Add billing (required, but free tier available)
4. Get API key
5. Restrict API key to your app

### Step 2: Unity Configuration (10 minutes)
1. Wait for ARCore Extensions package to install (Unity will auto-import)
2. Go to: Edit → Project Settings → XR Plug-in Management → ARCore Extensions
3. Enable ARCore Extensions
4. Set Authentication Strategy: "API Key"
5. Paste your API key
6. Set Cloud Anchor Mode: "Enabled"

### Step 3: Scene Setup (5 minutes)
1. Select "AR Session Origin" → Add Component → "AR Anchor Manager"
2. Select "AR Session" → Add Component → "ARCore Extensions"
3. Create empty GameObject "CloudAnchorManager" → Add "Cloud Anchor Manager" script
4. Assign AR Anchor Manager reference

### Step 4: Build and Test (15 minutes)
1. Build APK
2. Install on phone
3. Test placing content
4. Close app
5. Reopen and verify content appears at exact location

## How It Works Now

**When Placing Content:**
1. User taps to place content
2. App creates local AR anchor
3. App uploads anchor to Google Cloud (gets cloud anchor ID)
4. Saves cloud anchor ID + content data to local storage

**When Loading Content:**
1. App reads saved data
2. For each content with cloud anchor ID:
   - Requests anchor from Google Cloud
   - Google resolves anchor using visual features
   - Content appears at exact location
3. Fallback to local position if cloud anchor fails

## Benefits

✅ **Centimeter accuracy** - Content appears exactly where placed
✅ **Persistent across sessions** - Works after app restart
✅ **Works across devices** - Share anchors between phones
✅ **Visual tracking** - Uses camera to recognize location

## Limitations

⚠️ **Requires internet** - To save/load cloud anchors
⚠️ **Needs visual features** - Blank walls don't work well
⚠️ **Good lighting required** - Dark environments may fail
⚠️ **Anchors expire** - Default 1 year (can be extended)

## Troubleshooting

**"ARCore Extensions not found"**
- Wait for package to finish importing
- Check Package Manager for errors

**"API key invalid"**
- Verify API key in ARCore Extensions settings
- Check API key restrictions in Google Cloud Console

**"Hosting failed"**
- Check internet connection
- Ensure good lighting
- Point at textured surfaces (not blank walls)

**"Resolution failed"**
- Point camera at same visual features where content was placed
- Ensure good lighting
- Move phone slowly to help recognition

## Cost

- Free tier: 250 cloud anchors/month
- After 250: $0.20 per anchor
- Set budget alerts to monitor usage

## Next Steps

1. Complete Google Cloud setup
2. Get your API key
3. Tell me when ready
4. I'll help with Unity configuration
5. Build and test!

