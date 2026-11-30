
using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 0.1f;

    private Renderer meshRenderer;
    private Material backgroundMaterial;
    private Vector2 offset;

    private void Awake()
    {
        meshRenderer = GetComponent<Renderer>();

        if (meshRenderer != null)
        {
            backgroundMaterial = meshRenderer.material;
        }
    }

    private void Update()
    {
        if (backgroundMaterial == null)
            return;

        offset.y += scrollSpeed * Time.deltaTime;

        if (backgroundMaterial.HasProperty("_BaseMap"))
        {
            backgroundMaterial.SetTextureOffset("_BaseMap", offset);
        }
        else if (backgroundMaterial.HasProperty("_MainTex"))
        {
            backgroundMaterial.SetTextureOffset("_MainTex", offset);
        }
    }
}
