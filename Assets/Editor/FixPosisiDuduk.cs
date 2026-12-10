using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class FixPosisiDuduk
{
    [MenuItem("Tools/Nanayo/Rapikan Semua Posisi & Arah Duduk")]
    public static void RapikanSemuaKursi()
    {
        GameObject[] semuaObj = Object.FindObjectsOfType<GameObject>(true);
        int jumlahDiperbaiki = 0;

        foreach (GameObject go in semuaObj)
        {
            if (!go.name.StartsWith("Titik_Duduk")) continue;

            Undo.RecordObject(go.transform, "Rapikan Titik Duduk");
            Vector3 pos = go.transform.position;
            float yaw = 0f;

            // 1. Kursi bulat bar dekat jendela kiri (X ~ 221.4) -> menghadap ke jendela (-X = 270)
            if (pos.x < 235f)
            {
                pos.y = 1.6f;
                yaw = 270f;
            }
            // 2. Sofa booth indoor (X ~ 255..272)
            else if (pos.x < 275f)
            {
                pos.y = 1.6f;

                // Perbaiki Titik_Duduk_1 (8) yang tadinya numpuk di X=257.61 biar pindah ke booth sebelah kanan
                if (go.name == "Titik_Duduk_1 (8)" && Mathf.Abs(pos.x - 257.61f) < 1f)
                {
                    pos.x = 268.6f;
                }

                // Sisi belakang booth (Z ~ 331) hadap ke meja (-Z = 180), sisi depan booth (Z ~ 321) hadap ke meja (+Z = 0)
                if (pos.z > 326f)
                {
                    yaw = 180f;
                    pos.z = 329.8f; // Sedikit maju biar punggung tidak nembus sandaran
                }
                else
                {
                    yaw = 0f;
                    pos.z = 322.2f; // Sedikit maju biar punggung tidak nembus sandaran
                }
            }
            // 3. Kursi outdoor teras (X > 275)
            else
            {
                pos.y = 0.65f;

                // Pasangan meja payung 1 (Z ~ 358-359 vs 348-350) & meja payung 2 (Z ~ 342-344 vs 334-336)
                bool sisiUtara = (pos.z > 353f) || (pos.z > 339f && pos.z < 346f);
                yaw = sisiUtara ? 180f : 0f;
            }

            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            EditorUtility.SetDirty(go.transform);
            jumlahDiperbaiki++;
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"[Nanayo] Berhasil merapikan {jumlahDiperbaiki} Titik_Duduk! Jangan lupa tekan Ctrl+S untuk menyimpan scene.");
        EditorUtility.DisplayDialog(
            "Posisi Duduk Dirapikan",
            $"Berhasil merapikan arah & posisi {jumlahDiperbaiki} Titik_Duduk (indoor & outdoor) tanpa mengubah hasil bake NavMesh.\n\nTekan Ctrl+S untuk menyimpan scene, lalu coba Play!",
            "OK"
        );
    }
}
