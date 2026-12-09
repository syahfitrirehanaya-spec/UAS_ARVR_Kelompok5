#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.AI;
using TMPro;

public class SetupCustomerOtomatis : Editor
{
    [MenuItem("Tools/Nanayo/Setup Customer & Zona Penyerahan Otomatis")]
    public static void SetupSemua()
    {
        PastikanTagCustomer();

        // Cari posisi patokan di sekitar Stand_Cone atau IceCreamMachine kalau ada
        Vector3 posisiKasir = new Vector3(240f, 6.2f, 355f);
        GameObject standCone = GameObject.Find("Stand_Cone");
        if (standCone != null)
        {
            posisiKasir = standCone.transform.position;
        }
        else
        {
            IceCreamMachine mesin = Object.FindObjectOfType<IceCreamMachine>();
            if (mesin != null) posisiKasir = mesin.transform.position + new Vector3(0f, 0f, -2f);
        }

        // 1. Zona_Penyerahan
        GameObject zonaPenyerahan = GameObject.Find("Zona_Penyerahan");
        if (zonaPenyerahan == null)
        {
            zonaPenyerahan = new GameObject("Zona_Penyerahan");
            zonaPenyerahan.transform.position = posisiKasir;
            BoxCollider bc = zonaPenyerahan.AddComponent<BoxCollider>();
            bc.isTrigger = true;
            bc.size = new Vector3(3f, 2f, 2f);
            zonaPenyerahan.AddComponent<ServingZone>();
            Undo.RegisterCreatedObjectUndo(zonaPenyerahan, "Buat Zona_Penyerahan");
        }

        // 2. Titik_Antri
        GameObject titikAntri = GameObject.Find("Titik_Antri");
        if (titikAntri == null)
        {
            titikAntri = new GameObject("Titik_Antri");
            titikAntri.transform.position = posisiKasir + new Vector3(0f, -1.5f, -3f);
            Undo.RegisterCreatedObjectUndo(titikAntri, "Buat Titik_Antri");
        }

        // 3. Titik_Keluar
        GameObject titikKeluar = GameObject.Find("Titik_Keluar");
        if (titikKeluar == null)
        {
            titikKeluar = new GameObject("Titik_Keluar");
            titikKeluar.transform.position = posisiKasir + new Vector3(0f, -1.5f, -12f);
            Undo.RegisterCreatedObjectUndo(titikKeluar, "Buat Titik_Keluar");
        }

        // 4. Titik_Duduk_1
        GameObject titikDuduk = GameObject.Find("Titik_Duduk_1");
        if (titikDuduk == null)
        {
            titikDuduk = new GameObject("Titik_Duduk_1");
            titikDuduk.transform.position = posisiKasir + new Vector3(-4f, -1.5f, -4f);
            titikDuduk.AddComponent<SeatPoint>();
            Undo.RegisterCreatedObjectUndo(titikDuduk, "Buat Titik_Duduk_1");
        }

        // 5. Buat Customer Prefab lengkap dengan model npc_casual (kalau ketemu)
        GameObject prefabCustomer = BuatCustomerPrefab();

        // 6. Customer_Spawner
        GameObject spawnerObj = GameObject.Find("Customer_Spawner");
        if (spawnerObj == null)
        {
            spawnerObj = new GameObject("Customer_Spawner");
            spawnerObj.transform.position = posisiKasir + new Vector3(0f, -1.5f, -12f);
            Undo.RegisterCreatedObjectUndo(spawnerObj, "Buat Customer_Spawner");
        }

        CustomerSpawner spawner = spawnerObj.GetComponent<CustomerSpawner>();
        if (spawner == null) spawner = spawnerObj.AddComponent<CustomerSpawner>();
        spawner.prefabCustomer = prefabCustomer;
        spawner.titikAntri = titikAntri.transform;
        spawner.titikKeluar = titikKeluar.transform;

        Selection.activeGameObject = spawnerObj;

        EditorUtility.DisplayDialog(
            "Setup Nanayo Selesai!",
            "Semua objek & Prefab Customer berhasil dibuat otomatis:\n" +
            "- Zona_Penyerahan (ServingZone)\n" +
            "- Customer_Spawner, Titik_Antri, Titik_Keluar, Titik_Duduk_1\n" +
            "- Assets/Customer_Prefab.prefab\n\n" +
            "Tinggal 2 langkah terakhir:\n" +
            "1. Geser posisi Titik_Antri, Titik_Keluar, Customer_Spawner, dan Titik_Duduk_1 (duplikat Ctrl+D untuk kursi lain) ke posisi pas di lantai.\n" +
            "2. Buka Window -> AI -> Navigation -> Bake lantai (Walkable) dan tembok/meja (Not Walkable).",
            "Siap!"
        );
    }

    static void PastikanTagCustomer()
    {
        Object[] asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (asset == null || asset.Length == 0) return;

        SerializedObject tagManager = new SerializedObject(asset[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == "Customer") return;
        }
        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = "Customer";
        tagManager.ApplyModifiedProperties();
    }

    static GameObject BuatCustomerPrefab()
    {
        string prefabPath = "Assets/Customer_Prefab.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (existing != null) return existing;

        GameObject root = new GameObject("Customer_Prefab");
        root.tag = "Customer";

        NavMeshAgent agent = root.AddComponent<NavMeshAgent>();
        agent.radius = 0.35f;
        agent.height = 1.8f;
        agent.speed = 2.5f;

        CapsuleCollider cap = root.AddComponent<CapsuleCollider>();
        cap.isTrigger = true;
        cap.center = new Vector3(0f, 1f, 0f);
        cap.height = 2f;
        cap.radius = 0.4f;

        CustomerAI ai = root.AddComponent<CustomerAI>();

        // Cari model npc_casual secara otomatis di folder Assets
        GameObject modelAsset = CariModelNPC();
        if (modelAsset != null)
        {
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
            visual.transform.SetParent(root.transform);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
        }
        else
        {
            GameObject placeholder = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            placeholder.name = "Model_Placeholder";
            Object.DestroyImmediate(placeholder.GetComponent<Collider>());
            placeholder.transform.SetParent(root.transform);
            placeholder.transform.localPosition = new Vector3(0f, 1f, 0f);
        }

        // Buat teks 3D pesanan di atas kepala
        GameObject teksObj = new GameObject("Teks_Pesanan");
        teksObj.transform.SetParent(root.transform);
        teksObj.transform.localPosition = new Vector3(0f, 2.35f, 0f);
        TextMeshPro tmp = teksObj.AddComponent<TextMeshPro>();
        tmp.text = "Pesan: Vanilla";
        tmp.fontSize = 3f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        ai.teksPesanan = tmp;

        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
        return savedPrefab;
    }

    static GameObject CariModelNPC()
    {
        string[] keywords = { "npc_csl", "npc_casual" };
        foreach (string kw in keywords)
        {
            string[] guids = AssetDatabase.FindAssets(kw);
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith(".prefab") || path.EndsWith(".fbx"))
                {
                    GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (go != null) return go;
                }
            }
        }
        return null;
    }
}
#endif
