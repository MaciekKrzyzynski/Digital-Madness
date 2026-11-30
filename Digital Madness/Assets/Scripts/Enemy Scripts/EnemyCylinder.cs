using UnityEngine;

public class EnemyCylinder : MonoBehaviour
{
    public Rigidbody rb;
    public Transform player;
    public Transform center;

    public bool clockwise = true;
    public float speed = 40f;
    public float radiusOffset = 0f;
    public Vector3 cylinderAxis = Vector3.right;
    public bool matchPlayerRadius = true;

    public float spriteAngleOffset = 0f;
    public Vector3 rotationOffset = Vector3.zero;
    private int lives = 2;
    private Vector3 axis;
    private Vector3 radialDir;
    private float alongAxis;
    private float startRadius;

    Vector3 Center => center != null ? center.position : Vector3.zero;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Awake()
    {
        if(rb == null) rb=GetComponent<Rigidbody>();
        rb.GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;

        if(player == null)
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) player = p.transform;
        }
        if (player == null) Debug.LogWarning("Enemy1Script: no player found on" + name);

    }
    
    void Start()
    {
        axis = cylinderAxis.normalized;
        Vector3 offset = rb.position - Center;
        Vector3 along = Vector3.Project(offset, axis);
        Vector3 radial = offset - along;

        alongAxis = Vector3.Dot(offset, axis);
        startRadius = radial.magnitude;

        radialDir = radial.sqrMagnitude > 0.0001f
            ? radial.normalized
            : Vector3.ProjectOnPlane(Vector3.up, axis).normalized;



    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float radius = startRadius;
        if(matchPlayerRadius && player != null)
        {
            Vector3 p = player.position - Center;
            radius = (p - Vector3.Project(p, axis)).magnitude;
        }
        radius += radiusOffset;

        float sign = clockwise ? 1f : -1f;
        float angle = sign * speed * Time.fixedDeltaTime;
        radialDir = (Quaternion.AngleAxis(angle, axis) * radialDir).normalized;


        rb.MovePosition(Center + axis * alongAxis + radialDir * radius);


        Vector3 heading = Vector3.Cross(axis, radialDir) * sign;
        Quaternion rot = Quaternion.LookRotation(-radialDir, heading)
                            * Quaternion.Euler(rotationOffset);

        rb.MoveRotation(rot);
    }

    public void TakeHit()
    {
        lives--;
        Debug.Log("Cylinder enemy hit " + lives);
        if (lives == 0) Destroy(gameObject);
    }


}
