# AR Cloud Anchors Setup Guide

## Step 1: Google Cloud Console Setup

### 1.1 Create Google Cloud Project
1. Go to: https://console.cloud.google.com
2. Sign in with your Google account
3. Click "Select a project" → "New Project"
4. Project name: `GeoMemory-AR`
5. Click "Create"

### 1.2 Enable ARCore API
1. In the search bar, type: "ARCore API"
2. Click on "ARCore API"
3. Click "Enable" button
4. Wait 1-2 minutes for activation

### 1.3 Enable Billing (Required)
1. Go to: Billing → Link a billing account
2. Click "Create billing account"
3. Add payment method (credit/debit card)
4. Free tier: 250 cloud anchors/month
5. Set budget alert at $5 to avoid surprises

### 1.4 Create API Key
1. Go to: APIs & Services → Credentials
2. Click "Create Credentials" → "API Key"
3. Copy the API key (save it somewhere safe)
4. Click "Restrict Key" (recommended):
   - API restrictions → Select "ARCore API"
   - Application restrictions → Android apps
   - Add package name: `com.geomemory.ar`
   - Add SHA-1 fingerprint (get from Unity)
5. Click "Save"

### 1.5 Get SHA-1 Fingerprint from Unity
1. In Unity: Edit → Project Settings → Player
2. Android tab → Publishing Settings
3. Keystore Manager → Create new keystore
4. Or use debug keystore:
   - Windows: `C:\Users\[USERNAME]\.android\debug.keystore`
   - Password: `android`
5. Get SHA-1 using keytool:
```bash
keytool -list -v -keystore "C:\Users\[USERNAME]\.android\debug.keystore" -alias androiddebugkey -storepass android -keypass android
```
6. Copy the SHA-1 fingerprint
7. Add it to Google Cloud Console API key restrictions

---

## Step 2: Unity Package Installation

### 2.1 Install ARCore Extensions
1. In Unity, the package is already added to `Packages/manifest.json`
2. Wait for Unity to download and import (5-10 minutes)
3. Check: Window → Package Manager → search "ARCore Extensions"

### 2.2 Configure ARCore Extensions
1. In Unity: Edit → Project Settings → XR Plug-in Management
2. Click "ARCore Extensions" tab
3. Check "Enable ARCore Extensions"
4. Android Authentication Strategy: "API Key"
5. Paste your API key from Google Cloud Console
6. Cloud Anchor Mode: "Enabled"

---

## Step 3: Scene Setup

### 3.1 Add AR Anchor Manager
1. Select "AR Session Origin" in Hierarchy
2. Add Component → "AR Anchor Manager"

### 3.2 Add ARCore Extensions Component
1. Select "AR Session" in Hierarchy
2. Add Component → "ARCore Extensions"
3. In Inspector, paste your API key

### 3.3 Add Cloud Anchor Manager
1. Create empty GameObject: "CloudAnchorManager"
2. Add Component → "Cloud Anchor Manager" script
3. Assign references:
   - Anchor Manager: Drag "AR Session Origin" (it has AR Anchor Manager)

---

## Step 4: Update Scripts (Already Done)

The following scripts have been created/updated:
- `CloudAnchorManager.cs` - Manages cloud anchor creation/resolution
- `ContentData.cs` - Updated to store cloud anchor IDs
- `ARPlacementController.cs` - Will be updated to use cloud anchors
- `SaveLoadManager.cs` - Saves cloud anchor IDs instead of positions

---

## Step 5: Testing

### 5.1 Test Cloud Anchor Creation
1. Build and install APK on phone
2. Open app, start AR
3. Place content (text/image/model)
4. Check Unity logs for "Cloud anchor created successfully: [ID]"

### 5.2 Test Cloud Anchor Resolution
1. Close app completely
2. Reopen app
3. Start AR and point camera at same location
4. Content should appear at exact position

### 5.3 Troubleshooting
- "API key invalid" → Check API key in ARCore Extensions settings
- "Hosting failed" → Check internet connection
- "Resolution failed" → Point camera at same visual features
- "Insufficient visual features" → Need textured surfaces, good lighting

---

## Cost Monitoring

### Check Usage
1. Go to: Google Cloud Console → APIs & Services → Dashboard
2. Click "ARCore API"
3. View usage metrics

### Set Budget Alert
1. Go to: Billing → Budgets & alerts
2. Create budget: $5
3. Set alert at 50%, 90%, 100%

---

## Free Tier Limits

- 250 cloud anchors per month = FREE
- After 250: $0.20 per anchor
- Anchors expire after 1 year (can be extended)

---

## Next Steps

After completing Google Cloud setup:
1. Get your API key
2. Tell me when ready
3. I'll update the scripts to use Cloud Anchors
4. Build and test!

