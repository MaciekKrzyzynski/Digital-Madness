using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject instructions;
    public GameObject levels;
    public GameObject Sphere;
    public GameObject Cylinder;
    public GameObject Plane;
    public GameObject Player;
    public GameObject playerCylinderAttach;
    public GameObject playerSphereAttach;
    public GameObject playerPlaneAttach;
    public GameObject projectilePrefab;
    public GameObject enemyManager;
    public GameObject heartsUI; 
    public Level level;
    public Material backgroundMaterial;
    private InputSystem_Actions controls;
    private bool inLevel = false;
    public GameObject[] enemies; 

    private void Awake()
    {
        controls = new InputSystem_Actions();
        level.currentLevel = 0;
        Cylinder.SetActive(false);
        Sphere.SetActive(false);
        playerCylinderAttach.SetActive(false);
        playerSphereAttach.SetActive(false);
        playerPlaneAttach.SetActive(false);
        enemyManager.SetActive(false);
        heartsUI.SetActive(false);
        projectilePrefab.GetComponent<ProjectileScript>().enabled = false;
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void Update()
    {
        if (controls.UI.Back.IsPressed() && inLevel)
        {
            showLevels();
            inLevel = false;
            level.currentLevel = 0;
            playerCylinderAttach.SetActive(false);
            playerSphereAttach.SetActive(false);
            playerPlaneAttach.SetActive(false);
            projectilePrefab.GetComponent<ProjectileScript>().enabled = false;
        }
    }
    public void ShowInstructions()
    {
        turnEverythingOff(); 
        instructions.SetActive(true);
        
    }

    public void ShowMainMenu()
    {
        turnEverythingOff(); 
        mainMenu.SetActive(true);
         
    }

    public void showLevels()
    {
        turnEverythingOff(); 
        levels.SetActive(true);
       
    }

    public void sphereLevel()
    {
        level.currentLevel = 3;
        Player.SetActive(true);
        Player.transform.SetParent(playerSphereAttach.transform, true);
        Player.transform.parent.gameObject.SetActive(true);
        Player.transform.parent.position = new Vector3(0.0f, 18.0f, 0.0f);
        Player.transform.localPosition = Vector3.zero;
        projectilePrefab.GetComponent<ProjectileScript>().enabled = true;
        backgroundMaterial.SetColor("_Colour", new Color(0.367f, 0.012f, 0.50f, 1f)); //Purple
        inLevel = true;
        enemyManager.SetActive(true);
        heartsUI.SetActive(true);

        enemies[2].SetActive(false);
        enemies[3].SetActive(false);
        enemies[4].SetActive(false);
        turnEverythingOff(); 
        Sphere.SetActive(true);
    }

    public void cylinderLevel()
    {
        level.currentLevel = 2;
        Player.SetActive(true);
        Player.transform.SetParent(playerCylinderAttach.transform, true);
        Player.transform.parent.gameObject.SetActive(true);
        Player.transform.parent.position = new Vector3(0.0f, 13.0f, 0.0f);
        Player.transform.localPosition = Vector3.zero;
        projectilePrefab.GetComponent<ProjectileScript>().enabled = true;
        backgroundMaterial.SetColor("_Colour", new Color(0.452f, 0.0f, 0.452f, 1f)); //Dark Purple
        inLevel = true;
        enemyManager.SetActive(true);
        enemies[0].SetActive(false);
        enemies[1].SetActive(false);
        heartsUI.SetActive(true);

        turnEverythingOff();
        Cylinder.SetActive(true);

    }

    public void planeLevel()
    {
        level.currentLevel = 1;
        Player.SetActive(true);
        Player.transform.SetParent(playerPlaneAttach.transform, true);
        Player.transform.parent.gameObject.SetActive(true);
        Player.transform.parent.position = new Vector3(0.0f, 1.0f, 0.0f);
        Player.transform.localPosition = Vector3.zero;
        projectilePrefab.GetComponent<ProjectileScript>().enabled = true;
        backgroundMaterial.SetColor("_Colour", new Color(0.574f, 0.66f, 0.464f, 1f)); //Light Green
        inLevel = true;
        heartsUI.SetActive(true);

        turnEverythingOff();
        Plane.SetActive(true);
    }
    public void game()
    {
        turnEverythingOff(); 
    }

    void turnEverythingOff()
    {
        Plane.SetActive(false);
        Sphere.SetActive(false);
        Cylinder.SetActive(false);
        instructions.SetActive(false);
        levels.SetActive(false);
        mainMenu.SetActive(false);
    }
}
