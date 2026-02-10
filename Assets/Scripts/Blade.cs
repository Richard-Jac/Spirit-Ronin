using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blade : MonoBehaviour
{
    private Rigidbody2D rb;
    public PlayerController player;
    private Vector2 lastPos;
    private Vector2 swipeDirection;
    // Start is called before the first frame update
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        lastPos = rb.position;
    }
    private void FixedUpdate()
    {
        SetBladeToInput();
        swipeDirection = (rb.position - lastPos).normalized;
        lastPos = rb.position;
    }
    private void SetBladeToInput()
    {
        Vector2 inputPos;
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            inputPos = Camera.main.ScreenToWorldPoint(touch.position);
        }
        else
        {
            inputPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }

        rb.MovePosition(inputPos);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (player != null)
                player.OnEnemyHit(other.transform.position);
            ProEnemy proEnemy = other.GetComponent<ProEnemy>();
            if (proEnemy != null)
            {
                Debug.Log("Hit: " + other.name);
                proEnemy.CheckBladeHit(swipeDirection);
                return;
            }
            BaseEnemy enemy = other.GetComponent<BaseEnemy>();
            if (enemy != null)
                enemy.Die();
        }
    }
}
