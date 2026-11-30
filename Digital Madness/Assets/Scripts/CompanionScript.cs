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
        controls.Player.Attack.performed += ctx =>
        {
            if (!firing)
            {
                StartCoroutine(ProjectileInterval());
            }
        };
    }

    void FixedUpdate()
    {
        playerRotation = Quaternion.Slerp(playerRotation, transform.parent.rotation, speed * Time.deltaTime);

        transform.position = Vector3.MoveTowards( transform.position,transform.parent.position + (playerRotation * originalPos), speed);

        transform.rotation = playerRotation;
    }
    void FireProjectile()
    {
        //Create Projectile 
        Quaternion spawnRotation = Quaternion.Euler(-90f, 0f, 95f);
        Vector3 spawnPosition = transform.position + transform.right * 0.2f;
        Instantiate(projectilePrefab, spawnPosition, transform.rotation * spawnRotation);
    }

    private IEnumerator ProjectileInterval()
    {

        firing = true;
        while (controls.Player.Attack.IsPressed())
        {
            FireProjectile();
            yield return new WaitForSeconds(0.2f);
        }
        firing = false;
    }
}
