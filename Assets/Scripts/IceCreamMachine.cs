using UnityEngine;

public class IceCreamMachine : MonoBehaviour
{
    [Header("Pengaturan 3 Rasa (Ubah di Inspector)")]
    public string namaRasa1 = "Vanilla";
    public Color warnaRasa1 = new Color(1f, 0.98f, 0.9f);

    public string namaRasa2 = "Strawberry";
    public Color warnaRasa2 = new Color(1f, 0.55f, 0.7f);

    public string namaRasa3 = "Cokelat";
    public Color warnaRasa3 = new Color(0.45f, 0.25f, 0.12f);

    [Header("Jarak & Durasi")]
    public float jarakDeteksi = 6f;
    public float durasiIsi = 1.5f;

    void Awake()
    {
        // Otomatis pastikan mesin minuman (zona_keran_minum) pakai 3 rasa minuman & warna yang benar
        if (gameObject.name.ToLowerInvariant().Contains("minum"))
        {
            if (string.IsNullOrEmpty(namaRasa1) || namaRasa1 == "Vanilla")
            {
                namaRasa1 = "Matcha";
                warnaRasa1 = new Color(0.482f, 0.682f, 0.369f);
            }
            if (string.IsNullOrEmpty(namaRasa2) || namaRasa2 == "Strawberry")
            {
                namaRasa2 = "Milk Tea";
                warnaRasa2 = new Color(0.784f, 0.624f, 0.447f);
            }
            if (string.IsNullOrEmpty(namaRasa3) || namaRasa3 == "Cokelat")
            {
                namaRasa3 = "Lemon Tea";
                warnaRasa3 = new Color(0.910f, 0.722f, 0.220f);
            }
            // Perbaiki warna Lemon Tea jika masih hijau dari settingan lama
            if (namaRasa3.Trim().ToLowerInvariant() == "lemon tea" && warnaRasa3.r < 0.5f && warnaRasa3.g > 0.5f)
            {
                warnaRasa3 = new Color(0.910f, 0.722f, 0.220f);
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) TekanTuasRasa(1);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) TekanTuasRasa(2);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) TekanTuasRasa(3);
    }

    IceCreamCone CariWadahTerdekat()
    {
        IceCreamCone[] semuaWadah = FindObjectsOfType<IceCreamCone>();
        float radiusEfektif = Mathf.Max(jarakDeteksi, 6f);

        IceCreamCone terdekatDipegang = null;
        float jarakMinDipegang = radiusEfektif;

        IceCreamCone terdekatBebas = null;
        float jarakMinBebas = radiusEfektif;

        foreach (IceCreamCone wadah in semuaWadah)
        {
            if (wadah == null) continue;
            float jarak = Vector3.Distance(transform.position, wadah.transform.position);
            if (jarak >= radiusEfektif) continue;

            // Prioritaskan wadah yang sedang dipegang di tangan player
            if (wadah.transform.parent != null)
            {
                if (jarak < jarakMinDipegang)
                {
                    jarakMinDipegang = jarak;
                    terdekatDipegang = wadah;
                }
            }
            else if (jarak < jarakMinBebas)
            {
                jarakMinBebas = jarak;
                terdekatBebas = wadah;
            }
        }
        return terdekatDipegang != null ? terdekatDipegang : terdekatBebas;
    }

    public void TekanTuasRasa(int nomorRasa)
    {
        IceCreamCone target = CariWadahTerdekat();
        if (target == null) return;

        string rasaDipilih = namaRasa1;
        Color warnaDipilih = warnaRasa1;

        if (nomorRasa == 2)
        {
            rasaDipilih = namaRasa2;
            warnaDipilih = warnaRasa2;
        }
        else if (nomorRasa == 3)
        {
            rasaDipilih = namaRasa3;
            warnaDipilih = warnaRasa3;
        }

        // Kirim progress = 1f agar langsung penuh (isFilled = true) dan tidak tergantung durasiIsi
        target.MulaiIsi(rasaDipilih, warnaDipilih, 1f);
        target.isFilled = true;
        target.rasa = rasaDipilih;

        // Pastikan warna juga ikut berubah walau wadah sudah pernah diisi rasa lain sebelumnya
        if (target.isiEskrim != null)
        {
            foreach (Renderer rend in target.isiEskrim.GetComponentsInChildren<Renderer>())
                rend.material.color = warnaDipilih;
        }

        Debug.Log($"[IceCreamMachine] {gameObject.name} -> Mengisi {target.name} rasa: '{target.rasa}' (isFilled={target.isFilled})");
    }

    // Fungsi buat tombol VR (XR Simple Interactable)
    public void A_IsiVanilla() => TekanTuasRasa(1);
    public void A_IsiStrawberry() => TekanTuasRasa(2);
    public void A_IsiCokelat() => TekanTuasRasa(3);
}