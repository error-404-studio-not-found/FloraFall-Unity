using System;
using System.Collections;
using System.Runtime.ExceptionServices;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DigCutscene : MonoBehaviour
{
    private bool cutsceneCompleted = false;
    private bool inCutscene = false;
    [SerializeField] private GameObject boss;
    private Rigidbody2D bossRig;
    private Animator bossAnimator;
    private GameObject player;
    private DruidGrowFramework DGF;
    private Rigidbody2D druidRig;
    private Animator druidAnimator;
    private Transform druidTransform;
    private DruidUI druidUI;
    private float zoomedOutSize = 6f;
    private PixelPerfectCamera ppc;
    private DruidFrameWork DF;
    [SerializeField] private Transform firstMoveTo;
    [SerializeField] private Transform firstcamPos;
    [SerializeField] private ParticleSystem digParticle;
    [SerializeField] private ParticleSystem digParticle2;
    private BoxCollider2D bossColision;
    [SerializeField] private DrillBoss drillBossScript;
    private int endPPU = 30;
    
    void Start()
    {
        bossAnimator = boss.GetComponent<Animator>();
        bossRig = boss.GetComponent<Rigidbody2D>();
        bossColision = boss.GetComponent<BoxCollider2D>();

        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            DF = player.GetComponent<DruidFrameWork>();
            druidTransform = player.GetComponent<Transform>();
            druidAnimator = player.GetComponent<Animator>();
            DGF = player.GetComponent<DruidGrowFramework>();
            druidRig = player.GetComponent<Rigidbody2D>();
            druidUI = player.GetComponent<DruidUI>();
        }

        ppc = Camera.main.GetComponent<PixelPerfectCamera>();
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (cutsceneCompleted) return;
        if (inCutscene) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            inCutscene = true;
            DruidFrameWork.inCutscene = true;
            CutsceneBars.Instance.CutsceneBarsStart();
            StartCoroutine(digCutsceneRoutine());
        }
    }

    private IEnumerator digCutsceneRoutine()
    {
        druidAnimator.SetTrigger("Reset");

        DGF.DeGrowAllPlants();
        druidAnimator.SetFloat("XVelo", 1);
        druidAnimator.SetFloat("YVelo", 0);
       
       
        while (Math.Abs(druidTransform.position.x - firstMoveTo.position.x) > 0.1)
        {
            druidRig.linearVelocityX = -DF.druidspeed;
            yield return null;
        }
        Debug.Log("FinishedWalk");
        druidRig.linearVelocityX = 0;
        druidAnimator.SetFloat("XVelo", 0);
        druidRig.constraints = RigidbodyConstraints2D.FreezeAll;
        FollowPlayer followPlayer = Camera.main.GetComponent<FollowPlayer>();

        var currentCamPos = Camera.main.transform.position;
        followPlayer.canFollow = false;
        float startOrtho = Camera.main.orthographicSize;
        ppc.assetsPPU = ppc.assetsPPU;
        ppc.enabled = false;
        float t = 0;
        while (t < 0.75f)
        {
            float progress = t / 0.75f;
            float easedT = progress * progress;

            Camera.main.orthographicSize = Mathf.Lerp(startOrtho, zoomedOutSize, easedT);
            float newX = Mathf.Lerp(currentCamPos.x, firstcamPos.position.x, easedT);
            float newY = Mathf.Lerp(currentCamPos.y, firstcamPos.position.y, easedT);
            Camera.main.transform.position = new Vector3(newX, newY, currentCamPos.z);
            t += Time.deltaTime;
            yield return null;
        }
        ppc.assetsPPU = endPPU;
        ppc.enabled = true;
        yield return new WaitForSeconds(1f);
        var emission = digParticle.emission;
        emission.enabled = true;
        followPlayer.ScreenShake(0.015f, 3f);
        yield return new WaitForSeconds(2f);
        bossAnimator.SetTrigger("Dig");
        var propellForce = 15;
        bossColision.enabled = false;
        bossRig.bodyType = RigidbodyType2D.Dynamic;
        bossRig.AddForceY(propellForce, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.2f);
        followPlayer.ScreenShake(0.1f, 0.5f);
        emission.enabled = false;
        digParticle2.Emit(3);
        yield return new WaitForSeconds(1);
        bossRig.linearVelocityY = 0;
        bossAnimator.SetTrigger("StopDig");
        t = 0;

        var currentRotation = boss.transform.rotation;
        while (t < 0.75f)
        {
            float progress = t / 0.75f;
            float easedT = progress * progress;
            t += Time.deltaTime;
            boss.transform.rotation = Quaternion.Lerp(currentRotation, Quaternion.identity, easedT);
            yield return null;
        }
        foreach (Animator animator in druidUI.healthAnimators)
        {
            animator.ResetTrigger("Appear");
            animator.ResetTrigger("Die");
        }

        boss.transform.rotation = Quaternion.identity;
        bossColision.enabled = true;
        yield return new WaitForSeconds(0.25f);
        followPlayer.ScreenShake(0.1f, 0.5f);
        yield return new WaitForSeconds(2);
        currentCamPos = Camera.main.transform.position;
        t = 0;
        while (t < 0.75f)
        {
            t += Time.deltaTime;
            float k = t / 0.75f;
            k = 1f - Mathf.Cos(k * Mathf.PI * 0.5f);
            Camera.main.orthographicSize = Mathf.Lerp(zoomedOutSize, startOrtho, k);
            float newX = Mathf.Lerp(currentCamPos.x, druidTransform.position.x, k);
            float newY = Mathf.Lerp(currentCamPos.y, druidTransform.position.y, k);

            Camera.main.transform.position = new Vector3(newX, newY, currentCamPos.z);

            yield return null;
        }
        ppc.assetsPPU = 32;
        ppc.enabled = true;
        followPlayer.canFollow = true;
        CutsceneBars.Instance.CutsceneBarsEnd();
        cutsceneCompleted = true;
        inCutscene = false;
        yield return new WaitForSeconds(1f);
        druidRig.constraints = RigidbodyConstraints2D.None;
        druidRig.constraints = RigidbodyConstraints2D.FreezeRotation;
        DruidFrameWork.inCutscene = false;
        yield return new WaitForSeconds(1);
        drillBossScript.enabled = true;
    }
}
