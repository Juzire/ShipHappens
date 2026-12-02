using System.Collections;
using UnityEngine;
using DG.Tweening;

public class BlackHoleHazard : MonoBehaviour
{
    [Header("Gravity & Damage")]
    [SerializeField] private float pullRadius = 5f;         
    [SerializeField] private float pullForce = 3f;  
    [SerializeField] private float eventHorizonRadius = 1f; 
    [SerializeField] private int damageAmount = 3;          
    [SerializeField] private float lifetime = 5f;            

    [Header("Visual Juice")]
    [SerializeField] private float rotationSpeed = 360f; 

    private Vector3 targetScale;
    private float nextDamageTime = 0f;

    private void Start()
    {
        targetScale = transform.localScale;
        transform.localScale = Vector3.zero;

        transform.DOScale(targetScale, 0.4f).SetEase(Ease.OutBack);

        transform.DORotate(new Vector3(0, 0, -360f), 360f / rotationSpeed, RotateMode.FastBeyond360)
            .SetLoops(-1, LoopType.Restart)
            .SetEase(Ease.Linear)
            .SetLink(gameObject);

        StartCoroutine(GravityPullRoutine());

        Invoke(nameof(CollapseAndDestroy), lifetime);
    }

    private void Update()
    {
        CheckEventHorizonHits();
    }

    private IEnumerator GravityPullRoutine()
    {
        while (true)
        {
            GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
            foreach (GameObject p in players)
            {
                if (p != null)
                {
                    float dist = Vector3.Distance(transform.position, p.transform.position);
                    if (dist <= pullRadius && dist > 0.1f)
                    {
                        float pullStrength = Mathf.Lerp(pullForce * 1.4f, pullForce * 0.3f, dist / pullRadius);
                        p.transform.position = Vector3.MoveTowards(p.transform.position, transform.position, pullStrength * Time.deltaTime);
                    }
                }
            }

            GameObject[] hazards = GameObject.FindGameObjectsWithTag("Hazard");
            foreach (GameObject h in hazards)
            {
                if (h != null && h != gameObject)
                {
                    float dist = Vector3.Distance(transform.position, h.transform.position);
                    if (dist <= pullRadius)
                    {
                        h.transform.position = Vector3.MoveTowards(h.transform.position, transform.position, pullForce * 0.7f * Time.deltaTime);
                    }
                }
            }

            yield return null;
        }
    }

    private void CheckEventHorizonHits()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject p in players)
        {
            if (p != null)
            {
                float dist = Vector3.Distance(transform.position, p.transform.position);
                if (dist <= eventHorizonRadius && Time.time >= nextDamageTime)
                {
                    PlayerController player = p.GetComponent<PlayerController>();
                    if (player != null)
                    {
                        player.HandleHazardHit(gameObject, damageAmount);
                        nextDamageTime = Time.time + 1f; 
                    }
                }
            }
        }
    }

    private void CollapseAndDestroy()
    {
        CancelInvoke();
        StopAllCoroutines();
        transform.DOKill();

        Sequence collapseSeq = DOTween.Sequence();
        collapseSeq.Append(transform.DOScale(targetScale * 1.25f, 0.12f).SetEase(Ease.OutQuad));
        collapseSeq.Append(transform.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack));
        collapseSeq.OnComplete(() => Destroy(gameObject));

        Camera.main.transform.DOShakePosition(0.2f, 0.3f, 15, 90f, false, true);
    }
}