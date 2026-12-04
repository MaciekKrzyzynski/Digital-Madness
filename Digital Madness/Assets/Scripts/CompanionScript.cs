using UnityEngine;
using System.Collections;

public class CompanionScript : MonoBehaviour
{
    public float speed = 0.1f;
    private Vector3 originalPos;
    private Quaternion playerRotation;
    private bool firing;
    private InputSystem_Actions controls;
    public GameObject projectilePrefab;
    private bool targetInRange = false;

    void Awake()
    {
        controls = new InputSystem_Actions();
    }
    void Start()
    {
        originalPos = transform.localPosition * transform.parent.localScale.x;
        playerRotation = transform.parent.rotation;
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void Update()
    {

    }

    void FixedUpdate()
    {
        playerRotation = Quaternion.Slerp(playerRotation, transform.parent.rotation, speed * Time.deltaTime);

        transform.position = Vector3.MoveTowards( transform.position,transform.parent.position + (playerRotation * originalPos), speed);


        transform.localRotation = Quaternion.Inverse(transform.parent.rotation) * FindNearestTarget() * Quaternion.Euler(0f, -90f, 0f);
        transform.localRotation = Quaternion.Euler(0.0f, transform.localEulerAngles.y, transform.localEulerAngles.z);

        if (targetInRange)
        {
            if (!firing)
            {
                StartCoroutine(ProjectileInterval());
            }
        }
        else
        {
            transform.rotation = playerRotation;
        }
    }
    void FireProjectile()
    {
        //Create Projectile 

        Quaternion spawnRotation = FindNearestTarget() * Quaternion.Euler(-90f, 0f, 0f);
        Vector3 spawnPosition = transform.position + transform.right * 0.2f;
        Instantiate(projectilePrefab, spawnPosition, spawnRotation);
    }

    private Quaternion FindNearestTarget()
    {
        targetInRange = false; 
        Vector3 closestDir = transform.forward;
        float closest = Mathf.Infinity;

        Collider[] hit = Physics.OverlapSphere(transform.position, 10.0f);

        for (int i = 0; i < hit.Length; i++)
        {
            if (!hit[i].CompareTag("Enemy")) continue;
            targetInRange = true; 
            Vector3 direction = hit[i].transform.position - transform.position;
            float dist = direction.sqrMagnitude;
            if (dist < closest)
            {
                closest = dist;
                closestDir = direction;
            }
        }

        return Quaternion.LookRotation(closestDir);
    }


    private IEnumerator ProjectileInterval()
    {

        firing = true;
        
        
            yield return new WaitForSeconds(0.2f);
            FireProjectile();
       
        firing = false;
    }
}
