using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARRaycastManager))]
public class ARPlacementController : MonoBehaviour
{
    [Header("AR Components")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private GPSARPositioning gpsPositioning;
    
    [Header("Reticle")]
    [SerializeField] private GameObject reticlePrefab;
    private GameObject reticleInstance;
    
    [Header("Content Prefabs")]
    [SerializeField] private GameObject imageContentPrefab;
    [SerializeField] private GameObject textContentPrefab;
    [SerializeField] private GameObject modelContentPrefab;

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private bool isPlacementMode = false;
    private string currentContentType;
    private ContentPayload currentPayload;

    private void Awake()
    {
        if (raycastManager == null)
            raycastManager = GetComponent<ARRaycastManager>();
    }

    private void Start()
    {
        if (reticlePrefab != null)
        {
            reticleInstance = Instantiate(reticlePrefab);
            reticleInstance.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isPlacementMode) return;

        UpdateReticle();

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            TryPlaceContent();
        }
    }

    private void UpdateReticle()
    {
        Vector2 screenCenter = new Vector2(Screen.width / 2, Screen.height / 2);

        if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            
            if (reticleInstance != null)
            {
                reticleInstance.SetActive(true);
                reticleInstance.transform.position = hitPose.position;
                reticleInstance.transform.rotation = hitPose.rotation;
            }
        }
        else
        {
            if (reticleInstance != null)
                reticleInstance.SetActive(false);
        }
    }

    private void TryPlaceContent()
    {
        Vector2 touchPosition = Input.GetTouch(0).position;

        if (raycastManager.Raycast(touchPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            PlaceContentAtPose(hitPose);
        }
    }

    private void PlaceContentAtPose(Pose pose)
    {
        GameObject contentPrefab = GetContentPrefab(currentContentType);
        if (contentPrefab == null)
        {
            Debug.LogError($"No prefab found for content type: {currentContentType}");
            return;
        }

        GameObject contentObject = Instantiate(contentPrefab, pose.position, pose.rotation);
        
        ARContentRenderer renderer = contentObject.GetComponent<ARContentRenderer>();
        if (renderer != null)
        {
            renderer.Initialize(currentContentType, currentPayload);
        }

        SaveContentData(pose, contentObject);
        
        ExitPlacementMode();
    }

    private void SaveContentData(Pose pose, GameObject contentObject)
    {
        if (!LocationManager.Instance.IsLocationReady)
        {
            Debug.LogWarning("Location not ready, content saved without GPS data");
        }

        ContentData data = new ContentData
        {
            type = currentContentType,
            latitude = LocationManager.Instance.CurrentLatitude,
            longitude = LocationManager.Instance.CurrentLongitude,
            position = new Vector3Data(pose.position),
            rotation = new Vector3Data(pose.rotation.eulerAngles),
            content = currentPayload,
            useCloudAnchor = false // Will be set to true after cloud anchor is created
        };

        // Try to create cloud anchor
        CloudAnchorManager.Instance.CreateCloudAnchor(
            pose,
            (cloudAnchorId, anchorObject) => {
                // Success - save with cloud anchor ID
                data.cloudAnchorId = cloudAnchorId;
                data.useCloudAnchor = true;
                
                // Attach content to cloud anchor
                contentObject.transform.SetParent(anchorObject.transform);
                contentObject.transform.localPosition = Vector3.zero;
                contentObject.transform.localRotation = Quaternion.identity;
                
                SaveLoadManager.Instance.SaveContent(data);
                Debug.Log($"Content saved with cloud anchor: {cloudAnchorId}");
            },
            (error) => {
                // Failed - save with local position only
                Debug.LogWarning($"Cloud anchor creation failed: {error}. Saving with local position.");
                SaveLoadManager.Instance.SaveContent(data);
            }
        );
    }

    public void EnterPlacementMode(string contentType, ContentPayload payload)
    {
        isPlacementMode = true;
        currentContentType = contentType;
        currentPayload = payload;
        
        if (planeManager != null)
            planeManager.enabled = true;
        
        Debug.Log($"Entered placement mode for: {contentType}");
    }

    public void ExitPlacementMode()
    {
        isPlacementMode = false;
        
        if (reticleInstance != null)
            reticleInstance.SetActive(false);
        
        if (planeManager != null)
            planeManager.enabled = false;
    }

    private GameObject GetContentPrefab(string type)
    {
        return type switch
        {
            "image" => imageContentPrefab,
            "text" => textContentPrefab,
            "model" => modelContentPrefab,
            _ => null
        };
    }

    public void LoadAndDisplayContent(List<ContentData> contentList)
    {
        foreach (ContentData data in contentList)
        {
            if (data.useCloudAnchor && !string.IsNullOrEmpty(data.cloudAnchorId))
            {
                // Load using cloud anchor
                LoadContentWithCloudAnchor(data);
            }
            else
            {
                // Load using local position (fallback)
                LoadContentWithLocalPosition(data);
            }
        }
    }

    private void LoadContentWithCloudAnchor(ContentData data)
    {
        CloudAnchorManager.Instance.ResolveCloudAnchor(
            data.cloudAnchorId,
            (anchorObject) => {
                // Success - instantiate content at anchor position
                GameObject contentPrefab = GetContentPrefab(data.type);
                if (contentPrefab == null) return;

                GameObject contentObject = Instantiate(contentPrefab, anchorObject.transform);
                contentObject.transform.localPosition = Vector3.zero;
                contentObject.transform.localRotation = Quaternion.identity;

                ARContentRenderer renderer = contentObject.GetComponent<ARContentRenderer>();
                if (renderer != null)
                {
                    renderer.Initialize(data.type, data.content);
                }

                Debug.Log($"Content loaded with cloud anchor: {data.cloudAnchorId}");
            },
            (error) => {
                // Failed - try loading with local position as fallback
                Debug.LogWarning($"Cloud anchor resolution failed: {error}. Using local position.");
                LoadContentWithLocalPosition(data);
            }
        );
    }

    private void LoadContentWithLocalPosition(ContentData data)
    {
        GameObject contentPrefab = GetContentPrefab(data.type);
        if (contentPrefab == null) return;

        Vector3 position;
        Quaternion rotation;

        // Use GPS positioning if available
        if (gpsPositioning != null && LocationManager.Instance.IsLocationReady)
        {
            position = gpsPositioning.CalculateARPosition(data.latitude, data.longitude);
            rotation = Quaternion.identity; // Will be adjusted to face camera
        }
        else
        {
            // Fallback to saved local position
            position = data.position.ToVector3();
            rotation = Quaternion.Euler(data.rotation.ToVector3());
        }

        GameObject contentObject = Instantiate(contentPrefab, position, rotation);

        // Make content face camera if using GPS
        if (gpsPositioning != null && LocationManager.Instance.IsLocationReady)
        {
            gpsPositioning.PositionContentAtGPS(contentObject, data.latitude, data.longitude);
        }

        ARContentRenderer renderer = contentObject.GetComponent<ARContentRenderer>();
        if (renderer != null)
        {
            renderer.Initialize(data.type, data.content);
        }

        Debug.Log($"Content loaded with GPS positioning at ({data.latitude}, {data.longitude})");
    }
}
