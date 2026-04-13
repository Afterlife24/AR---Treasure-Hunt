using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocationManager : MonoBehaviour
{
    private static LocationManager _instance;
    public static LocationManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("LocationManager");
                _instance = go.AddComponent<LocationManager>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    public double CurrentLatitude { get; private set; }
    public double CurrentLongitude { get; private set; }
    public bool IsLocationReady { get; private set; }

    private const float PROXIMITY_RADIUS_METERS = 50f;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartLocationService()
    {
        // Request location permission on Android
        #if UNITY_ANDROID
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.FineLocation))
        {
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.FineLocation);
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.CoarseLocation);
        }
        #endif

        StartCoroutine(InitializeLocation());
    }

    private IEnumerator InitializeLocation()
    {
        // Wait for permission on Android
        #if UNITY_ANDROID
        int permissionWait = 10;
        while (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.FineLocation) && permissionWait > 0)
        {
            yield return new WaitForSeconds(1);
            permissionWait--;
        }
        
        if (permissionWait < 1)
        {
            Debug.LogError("Location permission not granted");
            yield break;
        }
        #endif

        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("Location services not enabled by user");
            yield break;
        }

        Input.location.Start(1f, 0.1f);

        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        if (maxWait < 1)
        {
            Debug.LogError("Location service initialization timed out");
            yield break;
        }

        if (Input.location.status == LocationServiceStatus.Failed)
        {
            Debug.LogError("Unable to determine device location");
            yield break;
        }

        CurrentLatitude = Input.location.lastData.latitude;
        CurrentLongitude = Input.location.lastData.longitude;
        IsLocationReady = true;

        Debug.Log($"Location initialized: {CurrentLatitude}, {CurrentLongitude}");
        
        StartCoroutine(UpdateLocation());
    }

    private IEnumerator UpdateLocation()
    {
        while (true)
        {
            yield return new WaitForSeconds(2f);
            
            if (Input.location.status == LocationServiceStatus.Running)
            {
                CurrentLatitude = Input.location.lastData.latitude;
                CurrentLongitude = Input.location.lastData.longitude;
            }
        }
    }

    public List<ContentData> GetNearbyContent()
    {
        List<ContentData> nearbyContent = new List<ContentData>();
        SavedContentCollection allContent = SaveLoadManager.Instance.GetAllContent();

        foreach (ContentData content in allContent.contents)
        {
            float distance = CalculateDistance(CurrentLatitude, CurrentLongitude, 
                                               content.latitude, content.longitude);
            
            if (distance <= PROXIMITY_RADIUS_METERS)
            {
                nearbyContent.Add(content);
                Debug.Log($"Found nearby content: {content.id} at {distance:F2}m");
            }
        }

        return nearbyContent;
    }

    /// <summary>
    /// Calculate bearing (direction) from current position to target GPS coordinates
    /// Returns angle in degrees (0 = North, 90 = East, 180 = South, 270 = West)
    /// </summary>
    public float CalculateBearing(double targetLat, double targetLon)
    {
        double lat1 = CurrentLatitude * Mathf.Deg2Rad;
        double lat2 = targetLat * Mathf.Deg2Rad;
        double dLon = (targetLon - CurrentLongitude) * Mathf.Deg2Rad;

        double y = Mathf.Sin((float)dLon) * Mathf.Cos((float)lat2);
        double x = Mathf.Cos((float)lat1) * Mathf.Sin((float)lat2) -
                   Mathf.Sin((float)lat1) * Mathf.Cos((float)lat2) * Mathf.Cos((float)dLon);

        double bearing = Mathf.Atan2((float)y, (float)x);
        bearing = bearing * Mathf.Rad2Deg;
        bearing = (bearing + 360) % 360; // Normalize to 0-360

        return (float)bearing;
    }

    /// <summary>
    /// Get all saved content with distance and bearing information
    /// </summary>
    public List<GeoTaggedContent> GetAllGeoTaggedContent()
    {
        List<GeoTaggedContent> geoTaggedList = new List<GeoTaggedContent>();
        SavedContentCollection allContent = SaveLoadManager.Instance.GetAllContent();

        foreach (ContentData content in allContent.contents)
        {
            float distance = CalculateDistance(CurrentLatitude, CurrentLongitude,
                                               content.latitude, content.longitude);
            float bearing = CalculateBearing(content.latitude, content.longitude);

            geoTaggedList.Add(new GeoTaggedContent
            {
                contentData = content,
                distanceMeters = distance,
                bearingDegrees = bearing
            });

            Debug.Log($"Content {content.id}: {distance:F2}m away at bearing {bearing:F1}°");
        }

        return geoTaggedList;
    }

    public float CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371000; // Earth radius in meters
        
        double dLat = (lat2 - lat1) * Mathf.Deg2Rad;
        double dLon = (lon2 - lon1) * Mathf.Deg2Rad;
        
        double a = Mathf.Sin((float)(dLat / 2)) * Mathf.Sin((float)(dLat / 2)) +
                   Mathf.Cos((float)(lat1 * Mathf.Deg2Rad)) * Mathf.Cos((float)(lat2 * Mathf.Deg2Rad)) *
                   Mathf.Sin((float)(dLon / 2)) * Mathf.Sin((float)(dLon / 2));
        
        double c = 2 * Mathf.Atan2(Mathf.Sqrt((float)a), Mathf.Sqrt((float)(1 - a)));
        
        return (float)(R * c);
    }
}


/// <summary>
/// Container for content with calculated GPS positioning data
/// </summary>
public class GeoTaggedContent
{
    public ContentData contentData;
    public float distanceMeters;
    public float bearingDegrees;
}
