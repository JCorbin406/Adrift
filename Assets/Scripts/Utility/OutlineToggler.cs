using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class OutlineToggler : MonoBehaviour
{
    public Material outlineMaterial;

    private Renderer rend;
    private Material[] originalMaterials;
    private bool outlineEnabled = false;

    void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
        originalMaterials = rend.materials;
    }

    public void EnableOutline()
    {
        if (outlineEnabled || outlineMaterial == null) return;

        Material[] newMats = new Material[originalMaterials.Length + 1];
        originalMaterials.CopyTo(newMats, 0);
        newMats[^1] = outlineMaterial;

        rend.materials = newMats;
        outlineEnabled = true;
    }

    public void DisableOutline()
    {
        if (!outlineEnabled) return;

        rend.materials = originalMaterials;
        outlineEnabled = false;
    }
}
