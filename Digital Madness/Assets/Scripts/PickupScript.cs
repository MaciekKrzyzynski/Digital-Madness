using UnityEngine;

public class PickupScript : MonoBehaviour
{
    public Level level;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (level.currentLevel == 0)
        {
          Destroy(gameObject);  
        } 
    }
}
