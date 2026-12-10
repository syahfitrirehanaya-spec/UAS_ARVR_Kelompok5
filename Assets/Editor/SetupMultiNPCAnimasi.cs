#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine.AI;
using TMPro;

public class SetupMultiNPCAnimasi : Editor
{
    // GUID persis dari model karakter Player yang ada di SampleScene kamu
    private const string PLAYER_CHAR_GUID = "d255fe8840e80634eac00ff04019b47c";

    [MenuItem("Tools/Nanayo/Setup Multi-NPC & Animasi Otomatis")]
    public static void SetupMultiNPC()
    {
        string ctrlPath = "Assets/Customer_Animator.controller";
        AnimatorController controller = BuatAtauUpdateAnimator(ctrlPath);

        List<GameObject> daftarModel = CariModelKarakterUtuh(6);
        if (daftarModel.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "Model Tidak Ditemukan",
                "Model karakter utuh belum ditemukan otomatis. Pastikan folder npc_casual_set_00 / Low Poly Young Girl masih ada di Assets.",
                "Oke"
            );
            return;
        }

        for (int i = 1; i <= 6; i++)
        {
            string oldPath = "Assets/Customer_Prefab_" + i + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(oldPath) != null)
                AssetDatabase.DeleteAsset(oldPath);
        }

        List<GameObject> prefabHasil = new List<GameObject>();
        for (int i = 0; i < daftarModel.Count; i++)
        {
            string prefabPath = "Assets/Customer_Prefab_" + (i + 1) + ".prefab";
            GameObject prefab = BuatCustomerPrefab(daftarModel[i], controller, prefabPath);
            if (prefab != null) prefabHasil.Add(prefab);
        }

        // Sambungkan ke Customer_Spawner + otomatis isi semua Titik_Antri (1, 2, 3)
        CustomerSpawner spawner = Object.FindObjectOfType<CustomerSpawner>();
        if (spawner != null)
        {
            Undo.RecordObject(spawner, "Setup Multi-NPC & Titik Antri");
            spawner.daftarPrefabCustomer = prefabHasil.ToArray();
            if (prefabHasil.Count > 0) spawner.prefabCustomer = prefabHasil[0];

            List<Transform> antrian = new List<Transform>();
            string[] namaAntri = { "Titik_Antri", "Titik_Antri (1)", "Titik_Antri (2)" };
            foreach (string na in namaAntri)
            {
                GameObject obj = GameObject.Find(na);
                if (obj != null) antrian.Add(obj.transform);
            }
            if (antrian.Count > 0)
            {
                spawner.daftarTitikAntri = antrian.ToArray();
                spawner.titikAntri = antrian[0];
            }

            EditorUtility.SetDirty(spawner);
            Selection.activeGameObject = spawner.gameObject;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        string daftarNama = "";
        foreach (GameObject m in daftarModel) daftarNama += "- " + m.name + "\n";

        EditorUtility.DisplayDialog(
            "Berhasil!",
            "Terbuat " + prefabHasil.Count + " variasi Customer utuh (Skala 5x setinggi Player):\n" + daftarNama +
            "\nSemua Titik_Antri (1-3) juga sudah disambungkan biar pelanggan nggak saling dorong!",
            "Sip!"
        );
    }

    static List<GameObject> CariModelKarakterUtuh(int maxCount)
    {
        List<GameObject> hasil = new List<GameObject>();
        HashSet<string> namaSudah = new HashSet<string>();

        // 1. Cari langsung dari folder yang sama dengan karakter Player (100% pasti karakter utuh!)
        string playerCharPath = AssetDatabase.GUIDToAssetPath(PLAYER_CHAR_GUID);
        if (!string.IsNullOrEmpty(playerCharPath))
        {
            string folder = Path.GetDirectoryName(playerCharPath).Replace("\\", "/");
            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { folder });
            foreach (string g in guids)
            {
                if (hasil.Count >= maxCount) break;
                string p = AssetDatabase.GUIDToAssetPath(g);
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (go != null && !namaSudah.Contains(go.name))
                {
                    namaSudah.Add(go.name);
                    hasil.Add(go);
                }
            }
        }

        // 2. Tambahan: cari prefab npc_csl_00_character_* (hanya yang ada kata "character")
        if (hasil.Count < maxCount)
        {
            string[] guids = AssetDatabase.FindAssets("character t:Prefab");
            foreach (string g in guids)
            {
                if (hasil.Count >= maxCount) break;
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (p.StartsWith("Packages/")) continue;
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (go != null && !namaSudah.Contains(go.name) && go.GetComponentInChildren<SkinnedMeshRenderer>() != null)
                {
                    namaSudah.Add(go.name);
                    hasil.Add(go);
                }
            }
        }

        return hasil;
    }

    static AnimatorController BuatAtauUpdateAnimator(string path)
    {
        AnimatorController ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (ctrl == null)
        {
            ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("IsSitting", AnimatorControllerParameterType.Bool);

            AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
            AnimatorState idle = sm.AddState("Idle");
            AnimatorState walk = sm.AddState("Walk");
            AnimatorState sit = sm.AddState("Sit");
            sm.defaultState = idle;

            var t1 = idle.AddTransition(walk);
            t1.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            t1.hasExitTime = false;

            var t2 = walk.AddTransition(idle);
            t2.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
            t2.hasExitTime = false;

            var t3 = idle.AddTransition(sit);
            t3.AddCondition(AnimatorConditionMode.If, 0, "IsSitting");
            t3.hasExitTime = false;

            var t4 = walk.AddTransition(sit);
            t4.AddCondition(AnimatorConditionMode.If, 0, "IsSitting");
            t4.hasExitTime = false;

            var t5 = sit.AddTransition(idle);
            t5.AddCondition(AnimatorConditionMode.IfNot, 0, "IsSitting");
            t5.hasExitTime = false;
        }
        return ctrl;
    }

    static GameObject BuatCustomerPrefab(GameObject modelAsset, AnimatorController ctrl, string prefabPath)
    {
        // Root tetap Scale (1,1,1) supaya NavMeshAgent & ukuran teks rapi;
        // Model visual child-nya yang di-scale (5,5,5) persis seperti Player!
        GameObject root = new GameObject(Path.GetFileNameWithoutExtension(prefabPath));
        root.tag = "Customer";
        root.transform.localScale = Vector3.one;

        NavMeshAgent agent = root.AddComponent<NavMeshAgent>();
        agent.radius = 1.2f;
        agent.height = 8.0f;
        agent.speed = 8.0f;
        agent.stoppingDistance = 0.5f;

        CapsuleCollider cap = root.AddComponent<CapsuleCollider>();
        cap.isTrigger = true;
        cap.center = new Vector3(0f, 4f, 0f);
        cap.height = 8f;
        cap.radius = 1.2f;

        CustomerAI ai = root.AddComponent<CustomerAI>();

        GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
        visual.transform.SetParent(root.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localScale = new Vector3(5f, 5f, 5f);

        Animator anim = visual.GetComponentInChildren<Animator>();
        if (anim == null) anim = visual.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;
        anim.applyRootMotion = false;

        GameObject teksObj = new GameObject("Teks_Pesanan");
        teksObj.transform.SetParent(root.transform);
        teksObj.transform.localPosition = new Vector3(0f, 9.2f, 0f);
        TextMeshPro tmp = teksObj.AddComponent<TextMeshPro>();
        tmp.text = "Pesan: Vanilla";
        tmp.fontSize = 8f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        ai.teksPesanan = tmp;

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
        return saved;
    }
}
#endif
