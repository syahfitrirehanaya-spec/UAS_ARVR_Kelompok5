using UnityEngine;

public class ServingZone : MonoBehaviour
{
    [Header("Pengaturan Penyerahan")]
    public float jarakDeteksi = 2.5f;
    public int totalPendapatan = 0;
    public int hargaPerPesanan = 15000;

    void Update()
    {
        IceCreamCone[] semuaItem = FindObjectsOfType<IceCreamCone>();
        if (semuaItem.Length == 0) return;

        CustomerAI[] semuaCustomer = FindObjectsOfType<CustomerAI>();
        if (semuaCustomer.Length == 0) return;

        foreach (IceCreamCone item in semuaItem)
        {
            // Harus sudah diisi & sudah dilepas dari tangan player (ditaruh di Stand_Cone / Nampan)
            if (!item.isFilled || item.transform.parent != null) continue;

            float jarak = Vector3.Distance(transform.position, item.transform.position);
            if (jarak > jarakDeteksi) continue;

            foreach (CustomerAI cust in semuaCustomer)
            {
                if (cust.status == CustomerAI.StatusCustomer.Menunggu &&
                    !string.IsNullOrEmpty(item.rasa) &&
                    cust.pesananSaatIni.ToLower() == item.rasa.ToLower())
                {
                    totalPendapatan += hargaPerPesanan;
                    Debug.Log("Pesanan " + item.rasa + " diterima! Total Pendapatan: Rp " + totalPendapatan);

                    cust.TerimaPesanan();
                    Destroy(item.gameObject);
                    return;
                }
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 0.4f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, jarakDeteksi);
    }
}
