using UnityEngine;
using UnityEngine.AI;

public class AutoDoor : MonoBehaviour
{
    [Header("Referensi Pintu")]
    public Transform pintuKaca;

    [Header("Pengaturan Bukaan")]
    public float openAngle = 90f; // Ubah ke -90 jika ingin membuka ke arah sebaliknya
    public float openSpeed = 4f;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private int peopleInZone = 0;

    void Start()
    {
        if (pintuKaca != null)
        {
            closedRotation = pintuKaca.localRotation;
            openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        }
    }

    void Update()
    {
        if (pintuKaca == null) return;

        Quaternion targetRot = peopleInZone > 0 ? openRotation : closedRotation;
        pintuKaca.localRotation = Quaternion.Slerp(pintuKaca.localRotation, targetRot, Time.deltaTime * openSpeed);
    }

    private bool IsValidVisitor(Collider other)
    {
        return other.CompareTag("Player")
            || other.CompareTag("Customer")
            || other.GetComponentInParent<CharacterController>() != null
            || other.GetComponentInParent<NavMeshAgent>() != null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsValidVisitor(other))
            peopleInZone++;
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsValidVisitor(other))
            peopleInZone = Mathf.Max(0, peopleInZone - 1);
    }
}