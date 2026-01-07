using UnityEngine;
using UnityEditor;
using System.IO;

public class ImagePrefabGenerator : EditorWindow
{
    public Sprite[] new_Cars;
    public Sprite[] damaged_Cars;

    public ParticleSystem carDropParticleSystem; 
    public ParticleSystem roundFire;             

    private int newCarCount = 10;
    private int damagedCarCount = 10;

    private string saveFolderPath = "Assets/Resources/GeneratedPrefabs";

    [MenuItem("EditorScripts/Car Image Prefab Generator")]
    public static void ShowWindow()
    {
        GetWindow<ImagePrefabGenerator>("Car Image Prefab Generator");
    }

    private void OnGUI()
    {
        GUILayout.Label("Car Image Prefab Generator", EditorStyles.boldLabel);

        SerializedObject so = new SerializedObject(this);

        GUILayout.Space(5);
        EditorGUILayout.PropertyField(so.FindProperty("new_Cars"), true);
        EditorGUILayout.PropertyField(so.FindProperty("damaged_Cars"), true);
        EditorGUILayout.PropertyField(so.FindProperty("carDropParticleSystem"), true);
        EditorGUILayout.PropertyField(so.FindProperty("roundFire"), true);
        so.ApplyModifiedProperties();

        GUILayout.Space(10);
        newCarCount = EditorGUILayout.IntField("How Many New Cars?", newCarCount);
        damagedCarCount = EditorGUILayout.IntField("How Many Damaged Cars?", damagedCarCount);

        GUILayout.Space(10);
        saveFolderPath = EditorGUILayout.TextField("Save Folder Path", saveFolderPath);

        GUILayout.Space(15);

        if (GUILayout.Button("Generate Prefabs"))
        {
            GeneratePrefabs();
        }
    }

    private void GeneratePrefabs()
    {
        if ((new_Cars == null || new_Cars.Length == 0) &&
            (damaged_Cars == null || damaged_Cars.Length == 0))
        {
            Debug.LogWarning("No car images assigned!");
            return;
        }

        if (!AssetDatabase.IsValidFolder(saveFolderPath))
        {
            Directory.CreateDirectory(saveFolderPath);
            AssetDatabase.Refresh();
        }

        string damagedCarTag = "Rustic";
        string unDamagedCarTag = "Undamaged";

        
        float scale = 0.17f;
        for (int i = 0; i < damagedCarCount; i++)
        {
            Sprite img = damaged_Cars[Random.Range(0, damaged_Cars.Length)];
            GenerateSingleCarPrefab(img, $"Damaged_{i + 1}", damagedCarTag, scale, false);
        }

        
        scale = 0.13f;
        for (int i = 0; i < newCarCount; i++)
        {
            Sprite img = new_Cars[Random.Range(0, new_Cars.Length)];
            GenerateSingleCarPrefab(img, $"NewCar_{i + 1}", unDamagedCarTag, scale, true);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Prefab generation completed!");
    }

    private void GenerateSingleCarPrefab(
        Sprite img,
        string prefabName,
        string tagName,
        float scale,
        bool isNewCar)
    {
        GameObject obj = new GameObject(prefabName);

        
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = img;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 40;

        obj.transform.localScale = new Vector3(scale, scale, 1);
        obj.tag = tagName;

        // Rigidbody
        Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;
        rb.freezeRotation = true;

        // Collider
        BoxCollider2D collider = obj.AddComponent<BoxCollider2D>();
        Vector2 spriteSize = sr.sprite.bounds.size;
        Vector2 scaledSize = spriteSize * scale;

        collider.size = new Vector2(scaledSize.x * 4f, scaledSize.y * 4.8f);
        collider.offset = new Vector2(0, scaledSize.y * 0.025f);

        PhysicsMaterial2D mat = new PhysicsMaterial2D($"{prefabName}_Friction");
        mat.friction = Random.Range(0f, 1f);
        collider.sharedMaterial = mat;

        
        if (!isNewCar && carDropParticleSystem != null)
        {
            ParticleSystem psInstance =
                PrefabUtility.InstantiatePrefab(carDropParticleSystem) as ParticleSystem;

            psInstance.transform.SetParent(obj.transform);
            psInstance.transform.localPosition = new Vector3(0f, -1.53f, 0f);
            psInstance.transform.localScale = Vector3.one;
            psInstance.gameObject.SetActive(false);
        }

        
        if (isNewCar && roundFire != null)
        {
            ParticleSystem roundFireInstance =
                PrefabUtility.InstantiatePrefab(roundFire) as ParticleSystem;

            ConfigureRoundFire(roundFireInstance, obj.transform);
            //updated new
            obj.AddComponent<BreakableCar>();
        }

        string prefabPath = $"{saveFolderPath}/{prefabName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(obj, prefabPath);

        DestroyImmediate(obj);
    }

    private void ConfigureRoundFire(ParticleSystem ps, Transform parent)
    {
        ps.transform.SetParent(parent);
        ps.transform.localPosition = Vector3.zero;

        ps.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
        ps.transform.localScale = new Vector3(5.380616f, 0.69948f, 5.380616f);

        ps.gameObject.isStatic = true;
        ps.gameObject.SetActive(false);
    }
}
