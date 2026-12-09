using UnityEngine;

public class SimpleGrabPC : MonoBehaviour
{
    public float jarakAmbil = 10f;
    public Transform titikPegang; // Seret Titik_Pegang ke sini

    private GameObject objekDipegang;
    private Rigidbody rbDipegang;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(0))
        {
            if (objekDipegang == null)
                CobaAmbil();
            else
                LepasObjek();
        }
    }

    void CobaAmbil()
    {
        IceCreamCone[] semuaCone = FindObjectsOfType<IceCreamCone>();
        IceCreamCone terdekat = null;
        float jarakMin = jarakAmbil;

        foreach (IceCreamCone cone in semuaCone)
        {
            float d = Vector3.Distance(transform.position, cone.transform.position);
            if (d < jarakMin)
            {
                jarakMin = d;
                terdekat = cone;
            }
        }

        if (terdekat != null)
        {
            objekDipegang = terdekat.gameObject;
            rbDipegang = objekDipegang.GetComponent<Rigidbody>();
            if (rbDipegang != null) rbDipegang.isKinematic = true;

            if (titikPegang != null)
            {
                objekDipegang.transform.SetParent(titikPegang);
                objekDipegang.transform.localPosition = Vector3.zero;
                objekDipegang.transform.localRotation = Quaternion.identity;
            }
        }
    }

    void LepasObjek()
    {
        objekDipegang.transform.SetParent(null);
        if (rbDipegang != null) rbDipegang.isKinematic = false;
        objekDipegang = null;
        rbDipegang = null;
    }
}