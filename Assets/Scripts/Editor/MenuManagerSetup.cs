using UnityEngine;
using UnityEditor;

public class MenuManagerSetup : EditorWindow
{
    [MenuItem("Tools/Setup Menu Manager")]
    public static void Setup()
    {
        // Check if MenuManager already exists
        MenuManager existingManager = FindObjectOfType<MenuManager>();
        if (existingManager != null)
        {
            Debug.Log("MenuManager already exists in the scene!");
            Selection.activeGameObject = existingManager.gameObject;
            return;
        }

        // Create new GameObject
        GameObject go = new GameObject("MenuManager");
        MenuManager manager = go.AddComponent<MenuManager>();
        
        // Try to find SaveManager to link if needed (though MenuManager uses singleton SaveManager)
        
        Debug.Log("MenuManager created successfully! Please assign the UI references (Menu Canvas, UI Canvas, etc.) in the Inspector.");
        Selection.activeGameObject = go;
    }
}
