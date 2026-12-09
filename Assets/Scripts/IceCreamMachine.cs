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
    public float jarakDeteksi = 4f;
    public float durasiIsi = 1.5f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) TekanTuasRasa(1);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) TekanTuasRasa(2);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) TekanTuasRasa(3);
    }

    IceCreamCone CariWadahTerdekat()
    {
        IceCreamCone[] semuaWadah = FindObjectsOfType<IceCreamCone>();
        IceCreamCone terdekat = null;
        float jarakMin = jarakDeteksi;

        foreach (IceCreamCone wadah in semuaWadah)
        {
            float jarak = Vector3.Distance(transform.position, wadah.transform.position);
            if (jarak < jarakMin)
            {
                jarakMin = jarak;
                terdekat = wadah;
            }
        }
        return terdekat;
    }

    public void TekanTuasRasa(int nomorRasa)
    {
        IceCreamCone target = CariWadahTerdekat();
        if (target == null) return;

        if (nomorRasa == 1)
            target.MulaiIsi(namaRasa1, warnaRasa1, durasiIsi);
        else if (nomorRasa == 2)
            target.MulaiIsi(namaRasa2, warnaRasa2, durasiIsi);
        else if (nomorRasa == 3)
            target.MulaiIsi(namaRasa3, warnaRasa3, durasiIsi);

        Debug.Log(gameObject.name + " -> Berhasil mengisi " + target.name + " (" + nomorRasa + ")");
    }

    // Fungsi buat tombol VR (XR Simple Interactable)
    public void A_IsiVanilla() => TekanTuasRasa(1);
    public void A_IsiStrawberry() => TekanTuasRasa(2);
    public void A_IsiCokelat() => TekanTuasRasa(3);
}