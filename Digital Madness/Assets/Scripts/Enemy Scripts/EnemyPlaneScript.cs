using UnityEngine;

public class EnemyPlaneScript : MonoBehaviour
{

    private Rigidbody rb;
    public Transform player;
    private AudioManager audioManager;
    public float moveSpeed = 4f;
    private float turnSpeed = 360f;
    public Vector3 rotationOffset = Vector3.zero;
    private float lives = 2;

    private Vector2 mapBoundsX = new Vector2(-17, 17);
    private Vector2 mapBoundsZ = new Vector2(-17, 17);

    public GameObject deathEffect;
    public GameObject powerUpShootPrefab;
    public GameObject powerUpLifePrefab;
    void Awake()
    {
        audioManager = GameObject.FindWithTag("AudioManager").GetComponent<AudioManager>();

        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p == null) p = GameObject.Find("Player");
            if (p != null) player = p.transform;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3 spawnPos = rb.position;
        float height = rb.position.y;
        spawnPos = new Vector3(
            Random.Range(mapBoundsX.x, mapBoundsX.y),
            height,
            Random.Range(mapBoundsZ.x, mapBoundsZ.y));//spawns enemy randomly within bounds

        Vector3 facing = player != null ? player.position - spawnPos : Vector3.forward;
        facing.y = 0;
        if (facing.sqrMagnitude < 0.01) facing = Vector3.forward;//starts the enemey facing towards the player when it spawns

        Quaternion startRot = Quaternion.LookRotation(facing.normalized, Vector3.up)
            * Quaternion.Euler(90f, 0f, 0f)
            * Quaternion.Euler(rotationOffset);//keeps the enemy facing towards the player throught the game

        transform.SetPositionAndRotation(spawnPos, startRot);
        rb.position = spawnPos;
        rb.rotation = startRot;


    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (player == null) return;
        Vector3 toPlayer = player.position - rb.position;//moves enemy towards player
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude < 0.01f) return;//checks if player and enemy are colliding

        Vector3 direction = toPlayer.normalized;

        Vector3 newPos = rb.position + direction * moveSpeed * Time.fixedDeltaTime;
        newPos.x = Mathf.Clamp(newPos.x, mapBoundsX.x, mapBoundsX.y);//males sure enemy position is in bounds
        newPos.z = Mathf.Clamp(newPos.z, mapBoundsZ.x, mapBoundsZ.y);
        rb.MovePosition(newPos);//moves in the new direction 

        Quaternion target = Quaternion.LookRotation(direction, Vector3.up)
                            * Quaternion.Euler(90f, 0f, 0f)
                            * Quaternion.Euler(rotationOffset);
        rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, target, turnSpeed * Time.fixedDeltaTime));
    }


    public void TakeHit(float dmg)
    {
        lives -= dmg;
        bool killed = lives <= 0;
        if (killed)
        {

            audioManager.enemyDies();

            Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
            int randomPowerUp = Random.Range(0, 6);
            if (randomPowerUp == 0)
            {
                Instantiate(powerUpShootPrefab, transform.position, Quaternion.identity);
            }
            else if (randomPowerUp == 1)
            {
                Instantiate(powerUpLifePrefab, transform.position, Quaternion.identity);
            }

        }


    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Projectile"))
        {
            TakeHit(1.0f);
        }
        else if (other.CompareTag("MiniProjectile"))
        {
            TakeHit(0.1f);
        }
    }
}