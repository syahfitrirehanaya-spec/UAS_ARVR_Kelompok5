using UnityEngine;

public class ConeSlot : MonoBehaviour
{
    public Transform titikSnap;
    private GameObject coneTerpasang;

    void Update()
    {
        if (coneTerpasang != null)
        {
            Transform target = titikSnap != null ? titikSnap : transform;
            float jarak = Vector3.Distance(coneTerpasang.transform.position, target.position);
            if (jarak > 0.25f || coneTerpasang.transform.parent != null)
            {
                coneTerpasang = null;
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (coneTerpasang != null) return;

        IceCreamCone cone = other.GetComponentInParent<IceCreamCone>();
        if (cone != null && cone.transform.parent == null)
        {
            Rigidbody rb = cone.GetComponent<Rigidbody>();
            // Kalau sudah isKinematic (sudah terpasang di lubang lain), jangan direbut!
            if (rb != null && rb.isKinematic) return;

            if (rb != null)
            {
                rb.isKinematic = true;
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            Transform target = titikSnap != null ? titikSnap : transform;
            cone.transform.position = target.position;
            cone.transform.rotation = target.rotation;

            coneTerpasang = cone.gameObject;
        }
    }
}