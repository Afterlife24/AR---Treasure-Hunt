using UnityEngine;
using TMPro;

public class ARContentRenderer : MonoBehaviour
{
    [Header("Content Components")]
    [SerializeField] private MeshRenderer imageRenderer;
    [SerializeField] private TextMeshPro textMesh;
    [SerializeField] private GameObject modelContainer;

    private string contentType;

    public void Initialize(string type, ContentPayload payload)
    {
        contentType = type;

        switch (type)
        {
            case "image":
                RenderImage(payload.imagePath);
                break;
            case "text":
                RenderText(payload.text);
                break;
            case "model":
                RenderModel(payload.modelName);
                break;
        }
    }

    private void RenderImage(string imagePath)
    {
        if (imageRenderer == null)
        {
            Debug.LogWarning("Image renderer not assigned");
            return;
        }

        // For now, use a placeholder texture
        // In production, load from imagePath
        Texture2D texture = CreatePlaceholderTexture();
        imageRenderer.material.mainTexture = texture;
        
        Debug.Log($"Image rendered: {imagePath}");
    }

    private void RenderText(string text)
    {
        if (textMesh == null)
        {
            Debug.LogWarning("TextMesh not assigned");
            return;
        }

        textMesh.text = text;
        textMesh.fontSize = 0.5f;
        textMesh.alignment = TextAlignmentOptions.Center;
        
        Debug.Log($"Text rendered: {text}");
    }

    private void RenderModel(string modelName)
    {
        if (modelContainer == null)
        {
            Debug.LogWarning("Model container not assigned");
            return;
        }

        // In production, load model from Resources or AssetBundle
        Debug.Log($"Model rendered: {modelName}");
    }

    private Texture2D CreatePlaceholderTexture()
    {
        Texture2D texture = new Texture2D(256, 256);
        Color[] pixels = new Color[256 * 256];
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color(0.5f, 0.7f, 1f, 1f);
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return texture;
    }
}
