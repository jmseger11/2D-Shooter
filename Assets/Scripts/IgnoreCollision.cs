using UnityEngine;

public class IgnoreCollision : MonoBehaviour
{
    [SerializeField] private string npcLayerName = "NPC";

    private void Start()
    {
        GameObject npc = GameObject.Find("npc1");
        int layer1 = npc != null ? npc.layer : LayerMask.NameToLayer(npcLayerName);
        int layer2 = gameObject.layer;

        if (layer1 >= 0)
        {
            Physics2D.IgnoreLayerCollision(layer1, layer2, true);
        }
    }
}