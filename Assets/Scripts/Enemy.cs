using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : BaseEnemy
{
    public float speed = 3f;
    private Vector3 target;
    private bool hasTarget = false;
    private Vector3 direction;
    private float stopDistanse;
    private bool reachedTarget = false;
    private Animator animator;
    private SpriteRenderer sr;
    public int damage = 5;
    public float attackRate = 10f;
    public int scoreValue = 5;
    private Health targetHealth;
    private Coroutine attackRoutine = null ;
    public AudioClip attackSfx;
    // Start is called before the first frame update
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
    public override void SetTarget(Vector3 t,Health health)
    {
        target = t;
        hasTarget = true;
        targetHealth = health;
        direction = (target - transform.position).normalized;
        direction.y = 0;
        stopDistanse = Random.Range(1f,4f);
    }
    // Update is called once per frame
    void Update()
    {
        if(!hasTarget) return;
        float distance = Mathf.Abs(target.x - transform.position.x);
        if (distance <= stopDistanse)
        {

            reachedTarget = true;
            if (animator!= null && animator.GetBool("isRunning")) animator.SetBool("isRunning", false);
            if (attackRoutine == null) attackRoutine = StartCoroutine(Attack());
        }
        if (!reachedTarget)
        {
            float newX = Mathf.MoveTowards(transform.position.x,target.x, speed*Time.deltaTime);
            transform.position = new Vector3(newX,transform.position.y,transform.position.z);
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

    public override void Die()
    {
        ScoreManager.Instance.AddScore(scoreValue);
        animator.SetTrigger("Die");
        GetComponent<Collider2D>().enabled = false;
        enabled = false;
        Destroy(gameObject, 0.8f);
    }

}
