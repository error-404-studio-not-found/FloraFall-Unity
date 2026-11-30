using System.Collections.Generic;
using UnityEngine;

public class PlantLitUpDetection : MonoBehaviour
{
    private HashSet<Collider2D> lightsInRange = new HashSet<Collider2D>();
    private ICavernPlant cavernPlant;

    private void Start()
    {
        cavernPlant = GetComponent<ICavernPlant>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("LightColliders"))
        {
            Debug.Log(collision.gameObject.name);
            lightsInRange.Add(collision);
            cavernPlant.setLit(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        
        if (collision.gameObject.layer == LayerMask.NameToLayer("LightColliders"))
        {
            lightsInRange.Remove(collision);

            if (lightsInRange.Count == 0)
            {
                cavernPlant.setLit(false);
            }
        }
    }
}