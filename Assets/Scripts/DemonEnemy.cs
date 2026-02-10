using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DemonEnemy : BaseEnemy
{
    public float speed = 3f;
    private Vector3 target;
    private bool hasTarget = false;
    private Vector3 direction;
    private float stopDistanse;
    private bool reachedTarget = false;
    private Animator animator;
    private SpriteRenderer sr;
    public int damage = 2;
    public float attackRate = 1f;
    public int scoreValue = 2;
    private Health targetHealth;
    private Coroutine attackRoutine = null;
    public bool canSplit = true;
    public int splitCount = 3;
    public float childScale = 0.5f;
    public int childScore = 1;
    public GameObject splitPrefab;
    public AudioClip attackSFX;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = Random.Range(0, 50);
            if (transform.position.x > target.x) sr.flipX = false;
            else sr.flipX = true;
        }
        if (animator != null)
            animator.SetBool("isRunning", true);
    }
    public override void SetTarget(Vector3 t, Health health)
    {
        target = t;
        hasTarget = true;
        targetHealth = health;
        direction = (target - transform.position).normalized;
        direction.y = 0;
        stopDistanse = Random.Range(1f, 5f);
        if (animator != null) animator.SetBool("isRunning", true);
    }

    // Update is called once per frame
    void Update()
    {
        if (!hasTarget)
        {
            return;
        }
        float distance = Mathf.Abs(target.x - transform.position.x);
        if (distance <= stopDistanse)
        {
            reachedTarget = true;
            if (animator != null && animator.GetBool("isRunning")) animator.SetBool("isRunning", false);
            if (attackRoutine == null) attackRoutine = StartCoroutine(Attack());
        }
        if (!reachedTarget)
        {
            float newX = Mathf.MoveTowards(transform.position.x, target.x, speed * Time.deltaTime);
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        }
    }
    IEnumerator Attack()
    {
        while (true)
        {
            if (targetHealth != null)
            {
                if (animator != null) animator.SetTrigger("Attack");
                targetHealth.TakeDamage(damage);
                SoundManager.Instance.PlaySFX(attackSFX);
            }

            yield return new WaitForSeconds(attackRate);
        }
    }
    public override void Die()
    {
        animator.SetTrigger("Die");
        if (canSplit)
        {
            for (int i = 0; i < splitCount; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(-1, 1), 0);
                GameObject clone = Instantiate(splitPrefab, transform.position + offset, Quaternion.identity);

                DemonEnemy e = clone.GetComponent<DemonEnemy>();
                e.SetTarget(target, targetHealth);
                e.canSplit = false;
                e.scoreValue = childScore;
                clone.transform.localScale = transform.localScale * childScale;
                e.EnableColliderAfterDelay(0.2f);
            }
        }
        enabled = false;
        GetComponent<Collider2D>().enabled = false;
        ScoreManager.Instance.AddScore(scoreValue);
        Destroy(gameObject, 0.5f);
    }
    public void EnableColliderAfterDelay(float delay)
    {
        StartCoroutine(EnableCollider(delay));
    }

    IEnumerator EnableCollider(float delay)
    {
        Collider2D col = GetComponent<Collider2D>();
        col.enabled = false;

        yield return new WaitForSeconds(delay);

        col.enabled = true;
    }
}
