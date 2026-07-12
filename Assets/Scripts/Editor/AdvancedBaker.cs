using UnityEngine;
using UnityEditor;
using UnityEngine.AI;
using System.Collections.Generic;

public class AdvancedBaker : EditorWindow
{
    [MenuItem("Bowerier/Advanced Terrain Bake (Kesin Çözüm)")]
    public static void BakeTerrain()
    {
        Terrain terrain = Terrain.activeTerrain;
        if (terrain == null)
        {
            EditorUtility.DisplayDialog("Hata", "Sahnede Terrain bulunamadı!", "Tamam");
            return;
        }

        // 1. Ayarları Yapılandır (Kritik Kısım)
        NavMeshBuildSettings settings = NavMesh.GetSettingsByID(0); // Default ayarları al
        settings.agentRadius = 0.5f;
        settings.agentHeight = 2.0f;
        settings.agentSlope = 45.0f;
        settings.agentClimb = 0.4f;
        
        // THESE SETTINGS ARE NOT SHOWN IN THE UI:
        settings.overrideVoxelSize = true;
        settings.voxelSize = 1.0f; // Daha kaba ama garanti bake (0.16 yerine 1.0)
        settings.overrideTileSize = true;
        settings.tileSize = 1024; // Büyük parçalar (Daha az fragmentation)

        // 2. Gather Resources (Terrain and Static Objects only)
        List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>();
        Bounds bounds = terrain.terrainData.bounds;
        bounds.center += terrain.transform.position;
        // Search alanını genişlet
        bounds.Expand(100.0f);

        // Terrain'i kaynağa ekle
        NavMeshBuilder.CollectSources(
            bounds, 
            ~0, 
            NavMeshCollectGeometry.PhysicsColliders, 
            0, 
            new List<NavMeshBuildMarkup>(), 
            sources
        );

        Debug.Log($"[AdvancedBaker] {sources.Count} adet kaynak bulundu. Bake işlemi başlıyor...");

        // 3. NavMesh Data Oluştur
        NavMeshData navMeshData = NavMeshBuilder.BuildNavMeshData(
            settings, 
            sources, 
            bounds, 
            terrain.transform.position, 
            Quaternion.identity
        );

        if (navMeshData != null)
        {
            // 4. Asset Olarak Kaydet
            string path = "Assets/CustomTerrainNavMesh.asset";
            AssetDatabase.CreateAsset(navMeshData, path);
            AssetDatabase.SaveAssets();

            Debug.Log($"[AdvancedBaker] NavMesh successfully generated and saved: {path}");

            // 5. Sahneye Loader Ekle
            GameObject loaderObj = GameObject.Find("NavMeshManager");
            if (loaderObj == null)
            {
                loaderObj = new GameObject("NavMeshManager");
            }
            
            NavMeshLoader loader = loaderObj.GetComponent<NavMeshLoader>();
            if (loader == null) loader = loaderObj.AddComponent<NavMeshLoader>();
            
            loader.navMeshData = navMeshData;
            
            EditorUtility.DisplayDialog("Başarılı", 
                "Bake işlemi tamamlandı!\n\n" +
                "'CustomTerrainNavMesh' generated and assigned to NavMeshManager object.\n\n" +
                "Artık arazinin her yerinde NavMesh çalışacaktır.", 
                "Süper");
        }
        else
        {
            EditorUtility.DisplayDialog("Hata", "Bake işlemi başarısız oldu.", "Kapat");
        }
    }
}
