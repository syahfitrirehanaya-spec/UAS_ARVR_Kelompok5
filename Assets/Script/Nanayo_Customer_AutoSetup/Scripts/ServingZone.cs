using UnityEngine;

public class ServingZone : MonoBehaviour
{
    [Header("Pengaturan Penyerahan")]
    public float jarakDeteksi = 6f;
    public int totalPendapatan = 0;
    public int hargaPerPesanan = 15000;

    private float nextDebugTime = 0f;

    void Update()
    {
        IceCreamCone[] semuaItem = FindObjectsOfType<IceCreamCone>();
        if (semuaItem.Length == 0) return;

        CustomerAI[] semuaCustomer = FindObjectsOfType<CustomerAI>();
        if (semuaCustomer.Length == 0) return;

        // Pastikan radius minimal 6 meter meski nilai lama di Inspector masih 2.5
        float radiusEfektif = Mathf.Max(jarakDeteksi, 6f);

        foreach (IceCreamCone item in semuaItem)
        {
            if (item == null || !item.isFilled) continue;

            // Jangan ambil kalau masih dipegang di tangan Player/Camera atau sudah dipegang Customer
            if (MasihDipegang(item.transform)) continue;

            // Cek jarak dari Zona_Penyerahan (pakai jarak horizontal XZ biar beda tinggi meja tidak menghalangi)
            Vector2 posZona = new Vector2(transform.position.x, transform.position.z);
            Vector2 posItem = new Vector2(item.transform.position.x, item.transform.position.z);
            float jarakXZ = Vector2.Distance(posZona, posItem);
            if (jarakXZ > radiusEfektif) continue;

            string rasaItem = (item.rasa ?? "").Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(rasaItem)) continue;

            bool cocok = false;
            foreach (CustomerAI cust in semuaCustomer)
            {
                if (cust == null) continue;
                if (cust.status != CustomerAI.StatusCustomer.Menunggu &&
                    cust.status != CustomerAI.StatusCustomer.KePengambilan) continue;

                string pesananCust = (cust.pesananSaatIni ?? "").Trim().ToLowerInvariant();
                if (pesananCust == rasaItem)
                {
                    totalPendapatan += hargaPerPesanan;
                    Debug.Log($"[ServingZone] Pesanan '{item.rasa}' diambil {cust.name}! Total Pendapatan: Rp {totalPendapatan}");
                    cust.TerimaPesanan(item.gameObject);
                    cocok = true;
                    return;
                }
            }

            if (!cocok && Time.time >= nextDebugTime)
            {
                nextDebugTime = Time.time + 2f;
                Debug.Log($"[ServingZone] Ada '{item.name}' (rasa='{item.rasa}') di zona {gameObject.name}, tapi belum ada customer menunggu rasa itu.");
            }
        }
    }

    bool MasihDipegang(Transform t)
    {
        if (t.parent == null) return false;
        // Kalau parent-nya adalah Camera, Player, Hand/Tangan, atau CustomerAI -> berarti sedang dipegang
        if (t.GetComponentInParent<Camera>() != null) return true;
        if (t.GetComponentInParent<CustomerAI>() != null) return true;
        string pName = t.parent.name.ToLowerInvariant();
        if (pName.Contains("hand") || pName.Contains("tangan") || pName.Contains("player") || pName.Contains("cam") || pName.Contains("hold"))
            return true;
        return false;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 0.4f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, Mathf.Max(jarakDeteksi, 6f));
    }
}
