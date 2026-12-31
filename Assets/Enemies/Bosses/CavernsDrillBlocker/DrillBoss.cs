using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class DrillBoss : MonoBehaviour
{
    EnemyDamage enemyDamage;
    Rigidbody2D rig;
    GameObject player;
    private bool canDig = true;
    private bool digging = false;
    [SerializeField] private float digTime;
    [SerializeField] private GameObject digBalls;
    [SerializeField] private int amountOfBalls;
    Animator animator;
    [SerializeField] private ParticleSystem digParticle2;
    [SerializeField] private ParticleSystem digParticle;
    BoxCollider2D groundCollider;
    SpriteRenderer bossSprite;
    FollowPlayer followPlayer;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        enemyDamage = GetComponent<EnemyDamage>();
        rig = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        groundCollider = GetComponent<BoxCollider2D>();
        followPlayer = Camera.main.GetComponent<FollowPlayer>();
        bossSprite = GetComponent<SpriteRenderer>();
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
        var startPos = transform.position;
        float rotateTime = 0.75f;
        int facingDirMult = bossSprite.flipX ? 1 : -1;
        float movDist = 3f;
        while (t < rotateTime)
        {
            t += Time.deltaTime;
            float progress = t / rotateTime;
            float easedT = progress * progress;
            
            transform.rotation = Quaternion.Lerp(startRotation, startRotation * Quaternion.Euler(0, 0, -90), easedT);
            transform.position = Vector2.Lerp(startPos, (Vector2)startPos + new Vector2(movDist * facingDirMult, 0), progress);
            yield return null;
        }
        t = 0;
        Vector2 digToPos = new Vector2(transform.position.x, transform.position.y - 5);
        float downTime = 2;
        startPos = transform.position;
        while (t < downTime)
        {
            t += Time.deltaTime;
            transform.position = Vector2.Lerp(startPos, digToPos, t / downTime);
            yield return null;
        }

        yield return new WaitForSeconds(digTime);
        transform.position = new Vector2(player.transform.position.x, transform.position.y);

        RaycastHit2D hit = Physics2D.Raycast((Vector2)transform.position + new Vector2(0, 8), Vector2.down, 1000, LayerMask.GetMask("Ground"));
        if (hit)
        {
            digParticle2.gameObject.transform.position = hit.point;
            digParticle.gameObject.transform.position = hit.point;
        }
        var emission = digParticle.emission;
        emission.enabled = true;
        followPlayer.ScreenShake(0.015f, 3f);
        yield return new WaitForSeconds(2f);
        emission.enabled = false;
        transform.rotation = Quaternion.Euler(0, 0, 90);
        rig.bodyType = RigidbodyType2D.Dynamic;
        var propellForce = 15;
        rig.AddForceY(propellForce, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.2f);
        followPlayer.ScreenShake(0.1f, 0.5f);
        digParticle2.Emit(3);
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
        yield return new WaitForSeconds(0.3f);
        followPlayer.ScreenShake(0.1f, 0.3f);

        yield return new WaitForSeconds(0.5f);
        digging = false;
        yield return new WaitForSeconds(5);
        canDig = true;
    }
}
