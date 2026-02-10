using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer sr;
    public AudioClip deathSFX;
    public AudioClip attackSFX;
    // Start is called before the first frame update
    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
    }
    public void OnEnemyHit(Vector3 enemyPos)
    {
        if (enemyPos.x > transform.position.x)
            sr.flipX = false;
        else
            sr.flipX = true;
        //SoundManager.Instance.PlaySFX(attackSFX);
        animator.SetTrigger("Attack");
    }
    public void OnHurt()
    {
        animator.SetTrigger("Hurt");
    }
    public void Die()
    {
        SoundManager.Instance.PlaySFX(deathSFX);
        sr.color = Color.red;

        UIManager.Instance.ShowGameOver();

        GetComponent<PlayerController>().enabled = false;
    }
}
