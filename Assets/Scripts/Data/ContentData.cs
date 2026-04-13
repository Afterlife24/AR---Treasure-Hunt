using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ContentData
{
    public string id;
    public string type; // "image", "text", "model"
    public double latitude;
    public double longitude;
    public Vector3Data position;
    public Vector3Data rotation;
    public ContentPayload content;
    
    // Cloud Anchor support
    public string cloudAnchorId; // Google Cloud Anchor ID
    public bool useCloudAnchor; // True if using cloud anchor, false if using local position

    public ContentData()
    {
        id = Guid.NewGuid().ToString();
        position = new Vector3Data();
        rotation = new Vector3Data();
        content = new ContentPayload();
        cloudAnchorId = "";
        useCloudAnchor = false;
    }
}

[Serializable]
public class Vector3Data
{
    public float x;
    public float y;
    public float z;

    public Vector3Data() { }

    public Vector3Data(Vector3 vector)
    {
        x = vector.x;
        y = vector.y;
        z = vector.z;
    }

    public Vector3 ToVector3()
    {
        return new Vector3(x, y, z);
    }
}

[Serializable]
public class ContentPayload
{
    public string text;
    public string imagePath;
    public string modelName;
}

[Serializable]
public class SavedContentCollection
{
    public List<ContentData> contents = new List<ContentData>();
}
