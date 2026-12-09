using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public GameObject prefabCustomer;
    public Transform titikAntri;
    public Transform titikKeluar;
    public float jedaSpawn = 6f;
    public int maxCustomerAktif = 3;

    private float timer = 1.5f;

    void Update()
    {
        if (prefabCustomer == null) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            if (FindObjectsOfType<CustomerAI>().Length < maxCustomerAktif)
            {
                GameObject baru = Instantiate(prefabCustomer, transform.position, transform.rotation);
                CustomerAI ai = baru.GetComponent<CustomerAI>();
                if (ai != null)
                {
                    ai.titikAntri = titikAntri;
                    ai.titikKeluar = titikKeluar;
                }
            }
            timer = jedaSpawn;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.5f, 0.6f);
    }
}
