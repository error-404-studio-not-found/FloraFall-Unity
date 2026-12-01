using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class RootPlatform : MonoBehaviour, IGrowablePlant, ICavernPlant
{
    private Animator animator;
    public bool glowdb = false;
    public bool candie = false;
    private bool litUp = false;
    public bool isLit => litUp;
    public void setLit(bool isLit)
    {
        litUp = isLit;
    }

    private int spirits = 1;
    public int spiritCost => spirits;
    public bool waterGrown = false;
    public void setWaterGrow(bool value)
    {
        waterGrown = value;
    }
    public bool WaterGrown => waterGrown;
    private bool canGrow = true;
    public bool CanGrow => canGrow;
    public bool IsGrown => glowdb;
    public bool CanDie => candie;
    [SerializeField] private Light2D light;
    [SerializeField] private CircleCollider2D collider;
    DruidGrowFramework DGF;
    private BoxCollider2D platform;
    [SerializeField] private GameObject Collide;
    private void Start()
    {
        animator = GetComponent<Animator>();
        DGF = GameObject.FindGameObjectWithTag("Player").GetComponent<DruidGrowFramework>();
    }
    private void Update()
    {
        if (!litUp && glowdb == true && candie == true)
        {
            DGF.DeGrowPlant(transform);
        }
    }

    public void Grow()
    {
        if (glowdb == false && canGrow && litUp)
        {
            StartCoroutine(GrowCycle());
        }
    }

    public void Die()
    {
        if (glowdb == true)
        {
            if (candie == true && canGrow)
            {
                StartCoroutine(diecycle());
            }
        }
    }

    private IEnumerator GrowCycle()
    {
        glowdb = true;
        canGrow = false;
        animator.SetTrigger("Grow");
        yield return new WaitForSeconds(0.3f);
        light.enabled = true;
        light.falloffIntensity = 1.0f;
        float targetInt = 0.3f;
        float t = 0;
        collider.enabled = true;
        Collide.AddComponent<BoxCollider2D>();
        platform = Collide.GetComponent<BoxCollider2D>();
        platform.enabled = true;
        platform.usedByEffector = true;
        while (t <= 1.5f)
        {
            light.falloffIntensity = Mathf.Lerp(light.falloffIntensity, targetInt, t / 1.5f);
            t += Time.deltaTime;
            yield return null;
        }


        canGrow = true;
        candie = true;
    }

     private IEnumerator diecycle()
    {
        candie = false;
        collider.enabled = false;
        animator.SetTrigger("Die");
        Destroy(platform);
        canGrow = false;
        light.enabled = false;
        yield return new WaitForSeconds(1.5f);
        //float targetInt = 1.0f;
        //float t = 0;
        //light.falloffIntensity = 0.3f;
        //while (t <= 1.5f)
        //{
        //    light.falloffIntensity = Mathf.Lerp(light.falloffIntensity, targetInt, t / 1.5f);
        //    t += Time.deltaTime;
        //    yield return null;
        //}
        canGrow = true;
        glowdb = false;
    }
}
