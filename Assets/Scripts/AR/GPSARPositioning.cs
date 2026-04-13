using UnityEngine;
using UnityEngine.XR.ARFoundation;

/// <summary>
/// Positions AR content based on GPS coordinates
/// Calculates real-world distance and direction from current GPS to target GPS
/// </summary>
public class GPSARPositioning : MonoBehaviour
{
    [SerializeField] private Transform arCameraTransform;

    private void Start()
    {
        if (arCameraTransform == null)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                arCameraTransform = mainCam.transform;
            }
        }
    }

    /// <summary>
    /// Calculate AR world position for content based on GPS coordinates
    /// </summary>
    public Vector3 CalculateARPosition(double targetLat, double targetLon)
    {
        if (!LocationManager.Instance.IsLocationReady)
        {
            Debug.LogWarning("GPS not ready, using default position");
            return arCameraTransform.position + arCameraTransform.forward * 5f;
        }

        // Calculate distance and bearing from current position to target
        float distance = LocationManager.Instance.CalculateDistance(
            LocationManager.Instance.CurrentLatitude,
            LocationManager.Instance.CurrentLongitude,
            targetLat,
            targetLon
        );

        float bearing = LocationManager.Instance.CalculateBearing(targetLat, targetLon);

        // Convert bearing to Unity world direction
        // Bearing: 0° = North, 90° = East, 180° = South, 270° = West
        // Unity: Forward = North, Right = East
        
        // Get camera's forward direction (where user is looking)
        Vector3 cameraForward = arCameraTransform.forward;
        cameraForward.y = 0; // Project to horizontal plane
        cameraForward.Normalize();

        // Calculate the angle offset from camera forward to north
        float cameraYaw = arCameraTransform.eulerAngles.y;
        
        // Calculate target direction in world space
        float targetAngle = bearing - cameraYaw;
        Quaternion rotation = Quaternion.Euler(0, targetAngle, 0);
        Vector3 direction = rotation * Vector3.forward;

        // Calculate position at distance in that direction
        Vector3 arPosition = arCameraTransform.position + (direction * distance);
        
        // Keep at ground level (y = 0 or slightly above)
        arPosition.y = 0.1f;

        Debug.Log($"GPS Positioning: Distance={distance:F2}m, Bearing={bearing:F1}°, AR Position={arPosition}");

        return arPosition;
    }

    /// <summary>
    /// Calculate AR rotation to face the camera
    /// </summary>
    public Quaternion CalculateARRotation()
    {
        // Make content face the camera
        Vector3 directionToCamera = arCameraTransform.position - transform.position;
        directionToCamera.y = 0; // Keep rotation on horizontal plane
        
        if (directionToCamera != Vector3.zero)
        {
            return Quaternion.LookRotation(directionToCamera);
        }
        
        return Quaternion.identity;
    }

    /// <summary>
    /// Position content at GPS coordinates
    /// </summary>
    public void PositionContentAtGPS(GameObject content, double latitude, double longitude)
    {
        Vector3 position = CalculateARPosition(latitude, longitude);
        content.transform.position = position;
        
        // Make content face camera
        Vector3 toCamera = arCameraTransform.position - position;
        toCamera.y = 0;
        if (toCamera != Vector3.zero)
        {
            content.transform.rotation = Quaternion.LookRotation(toCamera);
        }
    }
}
