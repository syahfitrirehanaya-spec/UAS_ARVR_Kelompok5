using UnityEngine;
using UnityEngine.AI;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

public class PasangObstacleCarve
{
    private const string CONTAINER_NAME = "Nanayo_NavObstacles";

    [MenuItem("Tools/Nanayo/Pasang Penghalang Otomatis (Kaca, Counter, Meja, Kursi)")]
    public static void PasangOtomatis()
    {
        GameObject container = GetOrCreateContainer(true);
        Vector3? posisiPintu = CariPosisiPintu();

        GameObject[] semuaObj = Object.FindObjectsOfType<GameObject>();
        HashSet<Transform> sudahDiproses = new HashSet<Transform>();
        int jumlah = 0;

        foreach (GameObject go in semuaObj)
        {
            if (go == null || !go.activeInHierarchy) continue;
            if (go.name == CONTAINER_NAME || go.transform.IsChildOf(container.transform)) continue;

            string namaLower = go.name.ToLowerInvariant();

            // Jangan pernah halangi pintu, lantai, terrain, player, customer, titik antri/duduk, atau mesin/zona
            if (namaLower.Contains("pintu") || namaLower.Contains("lantai") || namaLower.Contains("terrain") ||
                namaLower.Contains("rumput") || namaLower.Contains("road") || namaLower.Contains("kanopi") ||
                namaLower.Contains("titik_") || namaLower.Contains("zona_") || namaLower.Contains("player") ||
                namaLower.Contains("customer") || namaLower.Contains("xr ") || namaLower.Contains("camera") ||
                namaLower.Contains("light") || namaLower.Contains("stand_") || namaLower.Contains("nampan") ||
                namaLower.Contains("cone") || namaLower.Contains("cup_"))
                continue;

            bool adalahKaca = namaLower.StartsWith("kaca_gede") || namaLower.Contains("kaca") || namaLower.Contains("pembatas");
            bool adalahCounter = namaLower == "counter" || namaLower == "mejacounter" || namaLower.Contains("counter");
            bool adalahFurnitur = namaLower.Contains("meja") || namaLower.Contains("table") ||
                                  namaLower.Contains("kursi") || namaLower.Contains("chair") ||
                                  namaLower.Contains("sofa") || namaLower.Contains("booth") ||
                                  namaLower.Contains("payung");

            if (!adalahKaca && !adalahCounter && !adalahFurnitur) continue;

            // Hindari duplikasi kalau parent-nya sudah kita proses
            if (SudahAdaParentDiSet(go.transform, sudahDiproses)) continue;

            Bounds? bOpt = HitungWorldBounds(go);
            if (!bOpt.HasValue) continue;
            Bounds b = bOpt.Value;

            // Skip objek raksasa (misal root bangunan) atau objek terlalu kecil
            if (b.size.x > 25f || b.size.z > 25f) continue;
            if (b.size.x < 0.2f && b.size.z < 0.2f) continue;

            // Jangan halangi area tepat di pintu masuk
            if (posisiPintu.HasValue)
            {
                Vector2 pObj = new Vector2(b.center.x, b.center.z);
                Vector2 pPintu = new Vector2(posisiPintu.Value.x, posisiPintu.Value.z);
                if (Vector2.Distance(pObj, pPintu) < 3.0f) continue;
            }

            // Pastikan ketebalan kaca/dinding minimal 1.0 supaya NavMesh terpotong rapi & tidak tembus
            Vector3 size = b.size;
            if (adalahKaca)
            {
                size.x = Mathf.Max(size.x, 1.0f);
                size.z = Mathf.Max(size.z, 1.0f);
            }
            else if (adalahFurnitur)
            {
                // Sedikit diperkecil 10% di XZ supaya lantai di depan kursi tetap punya ruang untuk duduk
                size.x = Mathf.Max(size.x * 0.9f, 0.8f);
                size.z = Mathf.Max(size.z * 0.9f, 0.8f);
            }
            size.y = Mathf.Max(size.y, 8f);

            BuatBoxObstacle(container.transform, "Obs_" + go.name, new Vector3(b.center.x, 2.0f, b.center.z), size);
            sudahDiproses.Add(go.transform);
            jumlah++;
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"[Nanayo] Berhasil memasang {jumlah} NavMesh Obstacle (Carve) di dalam '{CONTAINER_NAME}'.");
        EditorUtility.DisplayDialog(
            "NavMesh Obstacle Terpasang",
            $"Berhasil memasang {jumlah} penghalang NavMesh (Carve) otomatis pada kaca, counter, meja, dan kursi!\n\n" +
            "Kalau masih ada meja/kursi lain yang belum bolong birunya di Scene view, tinggal pilih objeknya lalu klik:\n" +
            "Tools -> Nanayo -> Pasang Carve pada Objek yang Dipilih.\n\nJangan lupa tekan Ctrl+S!",
            "OK"
        );
    }

    [MenuItem("Tools/Nanayo/Pasang Carve pada Objek yang Dipilih (Selected)")]
    public static void PasangPadaPilihan()
    {
        GameObject[] terpilih = Selection.gameObjects;
        if (terpilih == null || terpilih.Length == 0)
        {
            EditorUtility.DisplayDialog("Belum Ada Objek Dipilih", "Pilih dulu kaca, meja, sofa, atau kursi di Hierarchy/Scene, lalu klik menu ini lagi.", "OK");
            return;
        }

        GameObject container = GetOrCreateContainer(false);
        int jumlah = 0;

        foreach (GameObject go in terpilih)
        {
            Bounds? bOpt = HitungWorldBounds(go);
            if (!bOpt.HasValue) continue;
            Bounds b = bOpt.Value;

            Vector3 size = b.size;
            size.x = Mathf.Max(size.x, 0.8f);
            size.z = Mathf.Max(size.z, 0.8f);
            size.y = Mathf.Max(size.y, 8f);

            BuatBoxObstacle(container.transform, "Obs_" + go.name, new Vector3(b.center.x, 2.0f, b.center.z), size);
            jumlah++;
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"[Nanayo] Berhasil memasang {jumlah} NavMesh Obstacle (Carve) pada objek terpilih.");
    }

    [MenuItem("Tools/Nanayo/Hapus Semua Penghalang Carve")]
    public static void HapusSemuaObstacle()
    {
        GameObject existing = GameObject.Find(CONTAINER_NAME);
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[Nanayo] Semua penghalang Carve dihapus.");
        }
    }

    static GameObject GetOrCreateContainer(bool bersihkanDulu)
    {
        GameObject existing = GameObject.Find(CONTAINER_NAME);
        if (existing != null && bersihkanDulu)
        {
            Undo.DestroyObjectImmediate(existing);
            existing = null;
        }
        if (existing == null)
        {
            existing = new GameObject(CONTAINER_NAME);
            Undo.RegisterCreatedObjectUndo(existing, "Buat Nanayo_NavObstacles");
        }
        existing.transform.position = Vector3.zero;
        existing.transform.rotation = Quaternion.identity;
        existing.transform.localScale = Vector3.one;
        return existing;
    }

    static void BuatBoxObstacle(Transform parent, string nama, Vector3 worldCenter, Vector3 worldSize)
    {
        GameObject obj = new GameObject(nama);
        obj.transform.SetParent(parent, false);
        obj.transform.position = worldCenter;
        obj.transform.rotation = Quaternion.identity;
        obj.transform.localScale = Vector3.one;

        NavMeshObstacle obs = obj.AddComponent<NavMeshObstacle>();
        obs.shape = NavMeshObstacleShape.Box;
        obs.center = Vector3.zero;
        obs.size = worldSize;
        obs.carving = true;
        obs.carveOnlyStationary = false;
    }

    static Bounds? HitungWorldBounds(GameObject go)
    {
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers == null || renderers.Length == 0) return null;

        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            b.Encapsulate(renderers[i].bounds);
        return b;
    }

    static bool SudahAdaParentDiSet(Transform t, HashSet<Transform> set)
    {
        Transform cur = t.parent;
        while (cur != null)
        {
            if (set.Contains(cur)) return true;
            cur = cur.parent;
        }
        return false;
    }

    static Vector3? CariPosisiPintu()
    {
        GameObject pintu = GameObject.Find("Pintu_Kaca") ?? GameObject.Find("Pintu");
        return pintu != null ? pintu.transform.position : (Vector3?)null;
    }
}
