using UnityEngine;

public class IceCreamCone : MonoBehaviour
{
    public GameObject isiEskrim;
    public bool isFilled = false;
    public string rasa = "";

    private Vector3 targetScale;

    void Start()
    {
        if (isiEskrim != null)
        {
            targetScale = isiEskrim.transform.localScale;
            if (!isFilled)
            {
                isiEskrim.transform.localScale = Vector3.zero;
                isiEskrim.SetActive(false);
            }
        }
    }

    public void MulaiIsi(string namaRasa, Color warnaRasa, float progress)
    {
        if (isiEskrim == null) return;

        if (!isiEskrim.activeSelf)
        {
            isiEskrim.SetActive(true);
            foreach (Renderer rend in isiEskrim.GetComponentsInChildren<Renderer>())
                rend.material.color = warnaRasa;
        }

        isiEskrim.transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, progress);

        if (progress >= 1f)
        {
            isFilled = true;
            rasa = namaRasa;
        }
    }
}