using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cat : BaseEnemy
{
    public float speed = 3f;
    private Vector3 target;
    private bool hasTarget = false;
    private Vector3 direction;
    private float stopDistanse;
    private bool reachedTarget = false;
    private Animator animator;
    private SpriteRenderer sr;
    public int healAmount = 10;
    public int penaltyDamage = 5;
    private Health targetHealth;
    private bool isDone = false;
    public AudioClip[] mewSounds;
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
        AudioClip sfx = mewSounds[Random.Range(0, mewSounds.Length)];
        SoundManager.Instance.PlaySFX(sfx);
    }
    public override void SetTarget(Vector3 t, Health health)
    {
        target = t;
        hasTarget = true;
        targetHealth = health;
        direction = (target - transform.position).normalized;
        direction.y = 0;
        stopDistanse = 2.5f;
    }
    // Update is called once per frame
    void Update()
    {
        if (!hasTarget || isDone) return;
        float distance = Mathf.Abs(target.x - transform.position.x);
        if (distance <= stopDistanse)
        {

            reachedTarget = true;
        }
        if (!reachedTarget)
        {
            float newX = Mathf.MoveTowards(transform.position.x, target.x, speed * Time.deltaTime);
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        } else StartCoroutine(JumpAndHeal());
    }
    IEnumerator JumpAndHeal()
    {
        isDone = true;

        if (animator != null)
        {
            animator.SetTrigger("Jump");
        }

        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(target.x, transform.position.y, transform.position.z);

        float jumpHeight = .7f;
        float jumpDuration = 0.4f;

        float timer = 0f;

        while (timer < jumpDuration)
        {
            timer += Time.deltaTime;
            float t = timer / jumpDuration;

            Vector3 pos = Vector3.Lerp(startPos, endPos, t);

            pos.y += Mathf.Sin(t * Mathf.PI) * jumpHeight;

            transform.position = pos;

            yield return null;
        }

        if (targetHealth != null)
        {
            targetHealth.Heal(healAmount);
        }

        Destroy(gameObject);
    }

    public override void Die()
    {
        if (isDone) return;
        isDone = true;
        if (targetHealth != null) targetHealth.TakeDamage(penaltyDamage);
        if(animator != null) animator.SetTrigger("Die");
        GetComponent<Collider2D>().enabled = false;
        enabled = false;
        Destroy(gameObject, 0.4f);
    }

}
