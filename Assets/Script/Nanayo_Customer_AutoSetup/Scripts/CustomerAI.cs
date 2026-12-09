using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class CustomerAI : MonoBehaviour
{
    public enum StatusCustomer { KeKasir, Menunggu, KeKursi, Duduk, Pulang }
    public StatusCustomer status = StatusCustomer.KeKasir;

    [Header("Menu Pesanan")]
    public string[] daftarMenu = { "Vanilla", "Strawberry", "Cokelat", "Matcha", "Milk Tea", "Lemon Tea" };
    public string pesananSaatIni;

    [Header("Referensi Titik & UI")]
    public Transform titikAntri;
    public Transform titikKeluar;
    public TextMeshPro teksPesanan;
    public float durasiDuduk = 8f;

    private NavMeshAgent agent;
    private Animator anim;
    private SeatPoint kursiDipilih;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();

        if (daftarMenu != null && daftarMenu.Length > 0)
        {
            pesananSaatIni = daftarMenu[Random.Range(0, daftarMenu.Length)];
        }
        UpdateTeks("");

        if (titikAntri != null && agent != null && agent.isOnNavMesh)
        {
            agent.SetDestination(titikAntri.position);
        }
    }

    void Update()
    {
        // Arahkan teks pesanan menghadap kamera player supaya gampang dibaca
        if (teksPesanan != null && Camera.main != null)
        {
            teksPesanan.transform.LookAt(Camera.main.transform);
            teksPesanan.transform.Rotate(0f, 180f, 0f);
        }

        if (agent == null || !agent.isOnNavMesh) return;

        if (anim != null)
        {
            anim.SetFloat("Speed", agent.velocity.magnitude);
        }

        if (status == StatusCustomer.KeKasir && SampaiTujuan())
        {
            status = StatusCustomer.Menunggu;
            if (titikAntri != null) transform.rotation = titikAntri.rotation;
            UpdateTeks("Pesan:\n" + pesananSaatIni);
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
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.25f;
    }

    public void TerimaPesanan()
    {
        if (status != StatusCustomer.Menunggu) return;

        UpdateTeks("Makasih!");
        kursiDipilih = CariKursiKosong();

        if (kursiDipilih != null)
        {
            kursiDipilih.isOccupied = true;
            status = StatusCustomer.KeKursi;
            agent.SetDestination(kursiDipilih.transform.position);
        }
        else
        {
            status = StatusCustomer.Pulang;
            if (titikKeluar != null) agent.SetDestination(titikKeluar.position);
        }
    }

    SeatPoint CariKursiKosong()
    {
        SeatPoint[] semuaKursi = FindObjectsOfType<SeatPoint>();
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

        if (kursiDipilih != null)
        {
            transform.position = kursiDipilih.transform.position;
            transform.rotation = kursiDipilih.transform.rotation;
        }
        if (anim != null) anim.SetBool("IsSitting", true);
        UpdateTeks("Enak!");

        yield return new WaitForSeconds(durasiDuduk);

        if (anim != null) anim.SetBool("IsSitting", false);
        if (kursiDipilih != null) kursiDipilih.isOccupied = false;

        agent.isStopped = false;
        status = StatusCustomer.Pulang;
        UpdateTeks("");

        if (titikKeluar != null)
        {
            agent.SetDestination(titikKeluar.position);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void UpdateTeks(string isi)
    {
        if (teksPesanan != null) teksPesanan.text = isi;
    }
}
