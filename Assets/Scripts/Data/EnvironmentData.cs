using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnvironmentData
{
    public List<string> pickedupItems;

    public List<TreeData> treeData;

    public List<string> animals;

    public List<StorageData> storage;

    public List<PlacedObjectData> placedObjects;

    public EnvironmentData(List<string> _pickedupItems, List<TreeData> _treeData, List<string> _animals, List<StorageData> _storage, List<PlacedObjectData> _placedObjects)
    {
        pickedupItems = _pickedupItems;
        treeData = _treeData;
        animals = _animals;
        storage = _storage;
        placedObjects = _placedObjects;
    }
}


[System.Serializable]
public class StorageData
{
    public List<string> items;
    public float[] position;
    public float[] rotation;
}

[System.Serializable]
public class TreeData
{
    public string name; // Tree Stump
    public float[] position;
    public float[] rotation;
}

[System.Serializable]
public class PlacedObjectData
{
    public string prefabName;
    public float[] position;
    public float[] rotation;
}