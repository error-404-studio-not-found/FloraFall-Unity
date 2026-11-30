using UnityEngine;

public class PlantLitUpDetection : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        ICavernPlant cavernPlant = collision.gameObject.GetComponent<ICavernPlant>();
        if (cavernPlant != null)
        {
            if (!cavernPlant.isLit)
            {
                cavernPlant.setLit(true);
            }
        }
    }
}
