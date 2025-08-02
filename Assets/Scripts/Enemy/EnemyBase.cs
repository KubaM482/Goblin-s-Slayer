using System;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public WaveGenerator waveGenerator;

    [Header("Stats")]
    [SerializeField] protected int startingBaseEnemyHealth = 100;
    [SerializeField] protected float movementSpeed = 4;
    [SerializeField] protected float attackRange = 1.5f;
    [SerializeField] protected int enemyDamage = 10;
    [SerializeField] protected float cooldownAttack = 2f;
    [SerializeField] protected LayerMask playerLayer;

    [Header("Inspector Attributes")]
    protected Transform player;
    protected HealthSystem healthSystem;
    protected Animator anim;
    protected Rigidbody2D rb;

    protected virtual void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
        healthSystem.Init(startingBaseEnemyHealth);
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        

    }

 

    protected virtual void EnemyDie()
    {

        Destroy(gameObject);
        if (waveGenerator != null)
            waveGenerator.OnEnemyKilled();
    }

 
}
