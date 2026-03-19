using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class DisableOutlineAtStart : MonoBehaviour
{
    void Start()
    {
        Renderer rend = GetComponent<Renderer>();
        if (rend.materials.Length > 1)
        {
            Material baseMaterial = rend.materials[0];
            rend.materials = new Material[] { baseMaterial };
        }
    }
}
