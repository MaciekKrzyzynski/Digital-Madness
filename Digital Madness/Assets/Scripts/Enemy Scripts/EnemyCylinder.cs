using UnityEngine;

public class EnemyCylinder : MonoBehaviour
{
    private Rigidbody rb;
    private Transform player;
    private Transform center;
    private AudioManager audioManager;
    private bool isClockwise = true;
    public float speed = 40f;
    private float radiusOffset = 13f;
    private Vector3 cylinderAxis = Vector3.right;
    private bool matchPlayerRadius = true;

    public Vector3 rotationOffset = Vector3.zero;
    private float lives = 2;
    private Vector3 axis;
    private Vector3 radialDir;
    private float alongAxis;
    private float startRadius;

    private float minY = -20f;
    private float maxY = 20f;
    public GameObject powerUpShootPrefab;
    public GameObject powerUpLifePrefab;
    Vector3 Center => center != null ? center.position : Vector3.zero;
    public GameObject deathEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        audioManager = GameObject.FindWithTag("AudioManager").GetComponent<AudioManager>();
        if (player == null)
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) player = p.transform;
        }

        if (center == null)
        {
            GameObject m = GameObject.FindWithTag("CylinderMap");
            if (m != null) player = m.transform;
            Debug.LogWarning("EnemyCylinder: no map found on" + name);
        }
    }

    void Start()//makes sure the enemy is facing the right way on the map and will move off in the right direction
    {

        isClockwise = Random.value > 0.5f;//random number to choose which way the enemy will move - clockwise / anti-clockwise
        axis = cylinderAxis.normalized;

        alongAxis = Random.Range(minY, maxY);

        Vector3 reference = Mathf.Abs(Vector3.Dot(axis, Vector3.up)) > 0.9f ? Vector3.right : Vector3.up;
        Vector3 perpendicular = Vector3.ProjectOnPlane(reference, axis).normalized;
        radialDir = Quaternion.AngleAxis(Random.Range(0f, 360f), axis) * perpendicular;

        Vector3 p = player != null ? player.position - Center : Vector3.zero;
        startRadius = (p - Vector3.Project(p, axis)).magnitude;


        rb.position = Center + axis * alongAxis + radialDir * startRadius;

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float radius = startRadius;
        if (matchPlayerRadius && player != null)
        {
            Vector3 p = player.position - Center;
            radius = (p - Vector3.Project(p, axis)).magnitude;
        }
        radius += radiusOffset;



        float sign = isClockwise ? 1f : -1f;
        float angle = sign * speed * Time.fixedDeltaTime;
        radialDir = (Quaternion.AngleAxis(angle, axis) * radialDir).normalized;


        rb.MovePosition(Center + axis * alongAxis + radialDir * radius);


        Vector3 heading = Vector3.Cross(axis, radialDir) * sign;
        Quaternion rot = Quaternion.LookRotation(-radialDir, heading)
                            * Quaternion.Euler(rotationOffset); //rotates onz axis for visuals

        rb.MoveRotation(rot);
    }

    public void TakeHit(float dmg)
    {

        lives-= dmg;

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