using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class CustomerAI : MonoBehaviour
{
    public enum StatusCustomer { KeKasir, Memesan, KePengambilan, Menunggu, KeKursi, Duduk, Pulang }
    public StatusCustomer status = StatusCustomer.KeKasir;

    [Header("Menu Pesanan")]
    public string[] daftarMenu = { "Vanilla", "Strawberry", "Cokelat", "Matcha", "Milk Tea", "Lemon Tea" };
    public string pesananSaatIni;

    [Header("Referensi Titik & UI")]
    public Transform titikAntri;   // Depan kasir (tempat memesan)
    public Transform titikAmbil;   // Titik_Antri (1) es krim / Titik_Antri (2) minuman
    public Transform titikKeluar;
    public TextMeshPro teksPesanan;
    public float durasiPesanDiKasir = 2.0f;
    public float durasiDuduk = 10f;

    [Header("Posisi Memegang Pesanan & Duduk")]
    public Vector3 posisiPegangPesanan = new Vector3(0.9f, 4.2f, 1.1f);
    public float offsetDudukMaju = 0.6f;   // Maju sedikit dari sandaran kursi supaya tidak nembus
    public float offsetDudukTinggi = 0.25f; // Naik sedikit supaya duduk pas di bantalan kursi

    private NavMeshAgent agent;
    private Animator anim;
    private SeatPoint kursiDipilih;
    private GameObject pesananDipegang;
    private float waktuMulaiJalan;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();

        if (anim != null) anim.applyRootMotion = false;

        if (daftarMenu != null && daftarMenu.Length > 0)
            pesananSaatIni = daftarMenu[Random.Range(0, daftarMenu.Length)];

        UpdateTeks("");

        if (titikAntri != null && agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.avoidancePriority = 50;
            MulaiJalanKe(titikAntri.position);
        }
    }

    void MulaiJalanKe(Vector3 tujuan)
    {
        if (agent == null || !agent.enabled) return;

        if (NavMesh.SamplePosition(tujuan, out NavMeshHit hit, 6f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
        else
            agent.SetDestination(tujuan);

        waktuMulaiJalan = Time.time;
    }

    void Update()
    {
        if (teksPesanan != null && Camera.main != null)
        {
            teksPesanan.transform.LookAt(Camera.main.transform);
            teksPesanan.transform.Rotate(0f, 180f, 0f);
        }

        if (agent == null || !agent.enabled || !agent.isOnNavMesh) return;

        if (anim != null)
            anim.SetFloat("Speed", agent.velocity.magnitude);

        if (status == StatusCustomer.KeKasir && SampaiTujuan())
        {
            StartCoroutine(ProsesPesanDiKasir());
        }
        else if (status == StatusCustomer.KePengambilan && SampaiTujuan())
        {
            status = StatusCustomer.Menunggu;
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            agent.avoidancePriority = 10;
            if (titikAmbil != null) transform.rotation = titikAmbil.rotation;
            UpdateTeks("Ambil:\n" + pesananSaatIni);
        }
        else if (status == StatusCustomer.KeKursi && SampaiTujuan())
        {
            StartCoroutine(ProsesDuduk());
        }
        else if (status == StatusCustomer.Pulang && SampaiTujuan())
        {
            Destroy(gameObject);
        }
    }

    bool SampaiTujuan()
    {
        if (Time.time - waktuMulaiJalan < 0.3f) return false;
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.6f;
    }

    IEnumerator ProsesPesanDiKasir()
    {
        status = StatusCustomer.Memesan;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        agent.avoidancePriority = 10;
        if (titikAntri != null) transform.rotation = titikAntri.rotation;

        UpdateTeks("Pesan:\n" + pesananSaatIni);
        yield return new WaitForSeconds(durasiPesanDiKasir);

        if (titikAmbil != null)
        {
            agent.isStopped = false;
            agent.avoidancePriority = 50;
            status = StatusCustomer.KePengambilan;
            MulaiJalanKe(titikAmbil.position);
        }
        else
        {
            status = StatusCustomer.Menunggu;
        }
    }

    public void TerimaPesanan(GameObject itemObj = null)
    {
        if (status != StatusCustomer.Menunggu && status != StatusCustomer.KePengambilan) return;

        if (itemObj != null)
        {
            pesananDipegang = itemObj;

            Rigidbody rb = itemObj.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            foreach (Collider col in itemObj.GetComponentsInChildren<Collider>())
                col.enabled = false;

            IceCreamCone coneComp = itemObj.GetComponent<IceCreamCone>();
            if (coneComp != null) Destroy(coneComp);

            itemObj.transform.SetParent(transform);
            itemObj.transform.localPosition = posisiPegangPesanan;
            itemObj.transform.localRotation = Quaternion.identity;
        }

        UpdateTeks("Makasih!");
        kursiDipilih = CariKursiKosong();

        agent.isStopped = false;
        agent.avoidancePriority = 50;

        if (kursiDipilih != null)
        {
            kursiDipilih.isOccupied = true;
            status = StatusCustomer.KeKursi;
            MulaiJalanKe(kursiDipilih.transform.position);
        }
        else
        {
            status = StatusCustomer.Pulang;
            if (titikKeluar != null) MulaiJalanKe(titikKeluar.position);
        }
    }

    SeatPoint CariKursiKosong()
    {
        SeatPoint[] semuaKursi = FindObjectsOfType<SeatPoint>();

        if (semuaKursi.Length == 0)
        {
            Transform[] semuaObj = FindObjectsOfType<Transform>();
            List<SeatPoint> baru = new List<SeatPoint>();
            foreach (Transform t in semuaObj)
            {
                if (t.name.StartsWith("Titik_Duduk"))
                    baru.Add(t.gameObject.AddComponent<SeatPoint>());
            }
            semuaKursi = baru.ToArray();
        }

        List<SeatPoint> kosong = new List<SeatPoint>();
        foreach (SeatPoint k in semuaKursi)
        {
            if (!k.isOccupied) kosong.Add(k);
        }
        if (kosong.Count == 0) return null;
        return kosong[Random.Range(0, kosong.Count)];
    }

    IEnumerator ProsesDuduk()
    {
        status = StatusCustomer.Duduk;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;

        // Matikan NavMeshAgent sementara saat duduk agar posisi duduk pas di kursi & tidak ditarik keluar oleh NavMesh
        Vector3 posisiLantaiSebelumDuduk = transform.position;
        agent.enabled = false;

        if (kursiDipilih != null)
        {
            transform.rotation = kursiDipilih.transform.rotation;
            transform.position = kursiDipilih.transform.position
                + kursiDipilih.transform.forward * offsetDudukMaju
                + Vector3.up * offsetDudukTinggi;
        }

        if (anim != null)
        {
            anim.SetFloat("Speed", 0f);
            anim.SetBool("IsSitting", true);
        }
        UpdateTeks("Enak!");

        yield return new WaitForSeconds(durasiDuduk);

        if (pesananDipegang != null)
        {
            Destroy(pesananDipegang);
            pesananDipegang = null;
        }

        if (anim != null) anim.SetBool("IsSitting", false);
        if (kursiDipilih != null) kursiDipilih.isOccupied = false;

        // Kembalikan ke lantai NavMesh lalu aktifkan lagi NavMeshAgent untuk jalan pulang
        if (NavMesh.SamplePosition(posisiLantaiSebelumDuduk, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            transform.position = hit.position;
        else
            transform.position = posisiLantaiSebelumDuduk;

        agent.enabled = true;
        agent.isStopped = false;
        agent.avoidancePriority = 50;
        status = StatusCustomer.Pulang;
        UpdateTeks("");

        if (titikKeluar != null)
            MulaiJalanKe(titikKeluar.position);
        else
            Destroy(gameObject);
    }

    void UpdateTeks(string isi)
    {
        if (teksPesanan != null) teksPesanan.text = isi;
    }
}