using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProEnemy : BaseEnemy
{
    public float speed = 2f;
    private Vector3 target;
    private bool hasTarget = false;
    private Vector3 direction;
    private float stopDistanse;
    private bool reachedTarget = false;
    private Animator animator;
    private SpriteRenderer sr;
    public int damage = 10;
    public float attackRate = 20f;
    public int scoreValue = 15;
    private Health targetHealth;
    private Coroutine attackRoutine = null;
    public SpriteRenderer arrowRenderer;
    // 0:Up  1:UpRight 2:Right 3:DownRight 4:Down 5:DownLeft 6:Left 7:UpLeft
    public Sprite[] arrowSprites;
    private Vector2 requiredDirection;
    private bool isDead = false;
    public float directionTolerance = 0.75f;
    public AudioClip deffendSfx;
    public AudioClip attackSfx;
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = Random.Range(0, 50);
            if (transform.position.x > target.x) sr.flipX = true;
            else sr.flipX = false;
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
        stopDistanse = Random.Range(3f, 8f);
        PickRandomDirection();
        UpdateArrowSprite();
    }
    // Update is called once per frame
    void Update()
    {
        if (!hasTarget||isDead) return;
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
                SoundManager.Instance.PlaySFX(attackSfx);
                targetHealth.TakeDamage(damage);
            }

            yield return new WaitForSeconds(attackRate);
        }
    }
    public void CheckBladeHit(Vector2 swipeDir)
    {
        if (swipeDir.magnitude < 0.1f)
        {
            Defend();
            return;
        }
        if (isDead) return;

        swipeDir = swipeDir.normalized;

        float dot = Vector2.Dot(swipeDir, requiredDirection);

        if (dot >= directionTolerance)
        {
            Die();
        }
        else
        {
            Defend();
        }
    }
    private void Defend()
    {
        reachedTarget = true;
        SoundManager.Instance.PlaySFX(deffendSfx);
        PickRandomDirection();
        UpdateArrowSprite();
        if (animator != null)
        {
            
            animator.SetBool("isRunning", false);
            animator.SetTrigger("Defend");
        }
    }
    private void PickRandomDirection()
    {
        Vector2[] dirs = new Vector2[]
        {
            Vector2.up,
            Vector2.down,
            Vector2.left,
            Vector2.right,
            new Vector2(1, 1).normalized,   // UpRight
            new Vector2(-1, 1).normalized,  // UpLeft
            new Vector2(1, -1).normalized,  // DownRight
            new Vector2(-1, -1).normalized  // DownLeft
        };

        requiredDirection = dirs[Random.Range(0, dirs.Length)];
    }
    private void UpdateArrowSprite()
    {
        if (arrowRenderer == null) return;
        if (arrowSprites == null || arrowSprites.Length < 8) return;

        if (requiredDirection == Vector2.up) arrowRenderer.sprite = arrowSprites[0];
        else if (requiredDirection == new Vector2(1, 1).normalized) arrowRenderer.sprite = arrowSprites[1];
        else if (requiredDirection == Vector2.right) arrowRenderer.sprite = arrowSprites[2];
        else if (requiredDirection == new Vector2(1, -1).normalized) arrowRenderer.sprite = arrowSprites[3];
        else if (requiredDirection == Vector2.down) arrowRenderer.sprite = arrowSprites[4];
        else if (requiredDirection == new Vector2(-1, -1).normalized) arrowRenderer.sprite = arrowSprites[5];
        else if (requiredDirection == Vector2.left) arrowRenderer.sprite = arrowSprites[6];
        else if (requiredDirection == new Vector2(-1, 1).normalized) arrowRenderer.sprite = arrowSprites[7];
    }
    public override void Die()
    {
        if(isDead) return;
        isDead = true;
        if (attackRoutine != null)
            StopCoroutine(attackRoutine);
        ScoreManager.Instance.AddScore(scoreValue);
        if (animator != null)
            animator.SetTrigger("Die");
        GetComponent<Collider2D>().enabled = false;
        enabled = false;
        Destroy(gameObject, 0.8f);
    }

}
