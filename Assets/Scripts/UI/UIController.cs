using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIController : MonoBehaviour
{
    [Header("Main Buttons")]
    [SerializeField] private Button startARButton;
    [SerializeField] private Button addContentButton;

    [Header("Content Selection Panel")]
    [SerializeField] private GameObject contentSelectionPanel;
    [SerializeField] private Button addImageButton;
    [SerializeField] private Button addTextButton;
    [SerializeField] private Button addModelButton;
    [SerializeField] private Button cancelButton;

    [Header("Text Input Panel")]
    [SerializeField] private GameObject textInputPanel;
    [SerializeField] private TMP_InputField textInputField;
    [SerializeField] private Button confirmTextButton;
    [SerializeField] private Button cancelTextButton;

    [Header("AR Components")]
    [SerializeField] private ARPlacementController placementController;
    [SerializeField] private GameObject arSession;

    [Header("Status")]
    [SerializeField] private TextMeshProUGUI statusText;

    private bool isARActive = false;

    private void Start()
    {
        SetupButtons();
        HideAllPanels();
        
        if (arSession != null)
            arSession.SetActive(false);

        LocationManager.Instance.StartLocationService();
        UpdateStatus("Ready. Tap Start AR to begin.");
    }

    private void SetupButtons()
    {
        startARButton?.onClick.AddListener(OnStartAR);
        addContentButton?.onClick.AddListener(OnAddContent);

        addImageButton?.onClick.AddListener(() => OnContentTypeSelected("image"));
        addTextButton?.onClick.AddListener(() => OnContentTypeSelected("text"));
        addModelButton?.onClick.AddListener(() => OnContentTypeSelected("model"));
        cancelButton?.onClick.AddListener(HideAllPanels);

        confirmTextButton?.onClick.AddListener(OnConfirmText);
        cancelTextButton?.onClick.AddListener(HideAllPanels);
    }

    private void OnStartAR()
    {
        if (arSession != null)
            arSession.SetActive(true);

        isARActive = true;
        UpdateStatus("AR Session started. Loading saved content...");
        
        if (addContentButton != null)
            addContentButton.interactable = true;

        // Automatically load ALL saved content when AR starts
        LoadAllSavedContent();
    }

    private void LoadAllSavedContent()
    {
        // Wait for GPS to be ready
        if (!LocationManager.Instance.IsLocationReady)
        {
            UpdateStatus("Waiting for GPS location...");
            Invoke(nameof(LoadAllSavedContent), 2f); // Try again in 2 seconds
            return;
        }

        var allContent = SaveLoadManager.Instance.GetAllContent();
        
        if (allContent != null && allContent.contents.Count > 0 && placementController != null)
        {
            placementController.LoadAndDisplayContent(allContent.contents);
            UpdateStatus($"Loaded {allContent.contents.Count} geo-tagged items");
        }
        else
        {
            UpdateStatus("No saved content. Detecting planes...");
        }
    }

    private void OnAddContent()
    {
        if (!isARActive)
        {
            UpdateStatus("Please start AR session first");
            return;
        }

        if (contentSelectionPanel != null)
            contentSelectionPanel.SetActive(true);
    }

    private void OnContentTypeSelected(string contentType)
    {
        if (contentType == "text")
        {
            ShowTextInputPanel();
        }
        else
        {
            ContentPayload payload = new ContentPayload();
            
            if (contentType == "image")
            {
                payload.imagePath = "placeholder_image.png";
            }
            else if (contentType == "model")
            {
                payload.modelName = "default_model";
            }

            StartPlacement(contentType, payload);
        }

        HideContentSelectionPanel();
    }

    private void ShowTextInputPanel()
    {
        if (textInputPanel != null)
        {
            textInputPanel.SetActive(true);
            textInputField.text = "";
        }
    }

    private void OnConfirmText()
    {
        string text = textInputField.text;
        
        if (string.IsNullOrEmpty(text))
        {
            UpdateStatus("Please enter some text");
            return;
        }

        ContentPayload payload = new ContentPayload { text = text };
        StartPlacement("text", payload);
        
        HideAllPanels();
    }

    private void StartPlacement(string contentType, ContentPayload payload)
    {
        if (placementController != null)
        {
            placementController.EnterPlacementMode(contentType, payload);
            UpdateStatus($"Tap on a plane to place {contentType}");
        }
    }



    private void HideAllPanels()
    {
        if (contentSelectionPanel != null)
            contentSelectionPanel.SetActive(false);
        
        if (textInputPanel != null)
            textInputPanel.SetActive(false);
    }

    private void HideContentSelectionPanel()
    {
        if (contentSelectionPanel != null)
            contentSelectionPanel.SetActive(false);
    }

    private void UpdateStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
        
        Debug.Log($"Status: {message}");
    }
}
