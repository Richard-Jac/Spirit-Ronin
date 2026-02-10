using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseEnemy : MonoBehaviour
{
    public abstract void SetTarget(Vector3 t, Health health);
    public abstract void Die();
}
