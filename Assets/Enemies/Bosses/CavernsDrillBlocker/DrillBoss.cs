using System.Collections;
using TMPro;
using UnityEngine;

public class DrillBoss : MonoBehaviour
{
    EnemyDamage enemyDamage;
    Rigidbody2D rig;
    private bool canDig = true;
    private bool digging = false;
    [SerializeField] private float digTime;
    [SerializeField] private GameObject digBalls;
    [SerializeField] private int amountOfBalls;
    Animator animator;
    [SerializeField] private GameObject digParticle;
    BoxCollider2D groundCollider;
    FollowPlayer followPlayer;

    void Start()
    {
        enemyDamage = GetComponent<EnemyDamage>();
        rig = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        groundCollider = GetComponent<BoxCollider2D>();
        followPlayer = Camera.main.GetComponent<FollowPlayer>();
    }

    void Update()
    {
        if (rig.bodyType == RigidbodyType2D.Dynamic && !enemyDamage.dead)
        {
            if (canDig && !digging)
            {
                StartCoroutine(DigRoutine());
            }
        }
    }

    private IEnumerator DigRoutine()
    {
        digging = true;
        canDig = false;
        animator.SetTrigger("Dig");
        rig.linearVelocity = Vector2.zero;
        transform.rotation = Quaternion.identity;
        rig.bodyType = RigidbodyType2D.Static;
        yield return new WaitForSeconds(1);
        float t = 0;
        groundCollider.enabled = false;
        var startRotation = transform.rotation;
        float rotateTime = 0.75f;

        while (t < rotateTime)
        {
            t += Time.deltaTime;
            float progress = t / rotateTime;
            float easedT = progress * progress;
            transform.rotation = Quaternion.Lerp(startRotation, startRotation * Quaternion.Euler(0, 0, -90), easedT);
            yield return null;
        }

        yield return new WaitForSeconds(digTime);

        yield return new WaitForSeconds(1f);
        rig.bodyType = RigidbodyType2D.Dynamic;
        var propellForce = 15;
        rig.AddForceY(propellForce, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.2f);
        followPlayer.ScreenShake(0.1f, 0.5f);
        transform.rotation = Quaternion.Euler(0, 0, 90);

        yield return new WaitForSeconds(1);
        rig.linearVelocityY = 0;
        animator.SetTrigger("StopDig");
        t = 0;

        var currentRotation = transform.rotation;
        while (t < 0.75f)
        {
            float progress = t / 0.75f;
            float easedT = progress * progress;
            t += Time.deltaTime;
            transform.rotation = Quaternion.Lerp(currentRotation, Quaternion.identity, easedT);
            yield return null;
        }

        transform.rotation = Quaternion.identity;
        groundCollider.enabled = true;
        yield return new WaitForSeconds(0.25f);
        followPlayer.ScreenShake(0.1f, 0.5f);

        yield return new WaitForSeconds(0.5f);
        digging = false;
        yield return new WaitForSeconds(5);
        canDig = true;
    }
}
