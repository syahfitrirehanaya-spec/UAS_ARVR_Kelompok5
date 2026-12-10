using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Daftar Model Customer (Acak setiap spawn)")]
    public GameObject[] daftarPrefabCustomer;
    public GameObject prefabCustomer;

    [Header("Alur Titik: Kasir -> Ambil Es Krim / Minuman -> Keluar")]
    public Transform titikKasir;         // Otomatis cari "Titik_Antri"
    public Transform titikAntriEskrim;   // Otomatis cari "Titik_Antri (1)"
    public Transform titikAntriMinuman;  // Otomatis cari "Titik_Antri (2)"
    public Transform titikKeluar;

    [HideInInspector] public Transform[] daftarTitikAntri;
    [HideInInspector] public Transform titikAntri;

    [Header("Pengaturan Spawn")]
    public float jedaSpawn = 5f;
    public int maxCustomerAktif = 4;

    private float timer = 1.5f;

    void Start()
    {
        if (titikKasir == null)
        {
            GameObject t0 = GameObject.Find("Titik_Antri");
            if (t0 != null) titikKasir = t0.transform;
        }
        if (titikAntriEskrim == null)
        {
            GameObject t1 = GameObject.Find("Titik_Antri (1)");
            if (t1 != null) titikAntriEskrim = t1.transform;
        }
        if (titikAntriMinuman == null)
        {
            GameObject t2 = GameObject.Find("Titik_Antri (2)");
            if (t2 != null) titikAntriMinuman = t2.transform;
        }
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            CustomerAI[] aktif = FindObjectsOfType<CustomerAI>();
            if (aktif.Length < maxCustomerAktif)
            {
                bool kasirKosong = !KasirSedangDipakai(aktif);
                bool eskrimKosong = titikAntriEskrim != null && !TitikAmbilDipakai(titikAntriEskrim, aktif);
                bool minumanKosong = titikAntriMinuman != null && !TitikAmbilDipakai(titikAntriMinuman, aktif);

                if (kasirKosong && (eskrimKosong || minumanKosong))
                {
                    bool pilihEskrim = (eskrimKosong && minumanKosong) ? (Random.value > 0.5f) : eskrimKosong;
                    GameObject pilihan = AmbilPrefabAcak();

                    if (pilihan != null)
                    {
                        GameObject baru = Instantiate(pilihan, transform.position, transform.rotation);
                        CustomerAI ai = baru.GetComponent<CustomerAI>();
                        if (ai != null)
                        {
                            ai.titikAntri = titikKasir != null ? titikKasir : (pilihEskrim ? titikAntriEskrim : titikAntriMinuman);
                            ai.titikKeluar = titikKeluar;

                            if (pilihEskrim)
                            {
                                ai.titikAmbil = titikAntriEskrim;
                                ai.daftarMenu = new string[] { "Vanilla", "Strawberry", "Cokelat" };
                            }
                            else
                            {
                                ai.titikAmbil = titikAntriMinuman;
                                ai.daftarMenu = new string[] { "Matcha", "Milk Tea", "Lemon Tea" };
                            }
                        }
                    }
                }
            }
            timer = jedaSpawn;
        }
    }

    bool KasirSedangDipakai(CustomerAI[] aktif)
    {
        foreach (CustomerAI c in aktif)
        {
            if (c.status == CustomerAI.StatusCustomer.KeKasir || c.status == CustomerAI.StatusCustomer.Memesan)
                return true;
        }
        return false;
    }

    bool TitikAmbilDipakai(Transform titik, CustomerAI[] aktif)
    {
        foreach (CustomerAI c in aktif)
        {
            if (c.titikAmbil == titik &&
                (c.status == CustomerAI.StatusCustomer.KeKasir ||
                 c.status == CustomerAI.StatusCustomer.Memesan ||
                 c.status == CustomerAI.StatusCustomer.KePengambilan ||
                 c.status == CustomerAI.StatusCustomer.Menunggu))
            {
                return true;
            }
        }
        return false;
    }

    GameObject AmbilPrefabAcak()
    {
        if (daftarPrefabCustomer != null && daftarPrefabCustomer.Length > 0)
        {
            GameObject p = daftarPrefabCustomer[Random.Range(0, daftarPrefabCustomer.Length)];
            if (p != null) return p;
        }
        return prefabCustomer;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.5f, 0.6f);
    }
}
