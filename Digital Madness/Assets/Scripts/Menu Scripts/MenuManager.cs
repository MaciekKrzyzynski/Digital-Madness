using System.Collections.Generic;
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
    public Level level;

    public SpawnManager spawnManager;
    public GameObject heartsPanel;
    public GameObject scoreDisplay;

    private readonly Dictionary<GameObject, Pose> attachStart = new Dictionary<GameObject, Pose>();
    private Quaternion playerStartLocalRot;

    private void Awake()
    {
        foreach (var a in new[] { playerCylinderAttach, playerSphereAttach, playerPlaneAttach })
            attachStart[a] = new Pose(a.transform.position, a.transform.rotation);

        playerStartLocalRot = Player.transform.localRotation;

        level.currentLevel = 0;
        Cylinder.SetActive(false);
        Sphere.SetActive(false);
        playerCylinderAttach.SetActive(false);
        playerSphereAttach.SetActive(false);
        playerPlaneAttach.SetActive(false);
        projectilePrefab.GetComponent<ProjectileScript>().enabled = false;

        SetHud(false);
    }

    void SetHud(bool visible)
    {
        heartsPanel.SetActive(visible);
        scoreDisplay.SetActive(visible);
    }

    void PrepareLevel(GameObject attach, int levelNumber, Vector3 spawnPos) //resets the level and position of player
    {
        level.currentLevel = levelNumber;

        attach.SetActive(true);
        Pose p = attachStart[attach];
        attach.transform.SetPositionAndRotation(p.position, p.rotation);

        Player.SetActive(true);
        Player.transform.SetParent(attach.transform, false);
        Player.transform.localRotation = playerStartLocalRot;
        Player.transform.position = spawnPos;

        var rb = Player.GetComponent<Rigidbody>();

        projectilePrefab.GetComponent<ProjectileScript>().enabled = true;

      
    }


    public void ShowInstructions()
    {
        turnEverythingOff(); 
        instructions.SetActive(true);
        SetHud(false);
    }

    public void ShowMainMenu()
    {
        turnEverythingOff(); 
        mainMenu.SetActive(true);
        SetHud(false);

    }

    public void showLevels()
    {
        turnEverythingOff(); 
        levels.SetActive(true);
        SetHud(false);

    }

    public void sphereLevel()
    {
        PrepareLevel(playerCylinderAttach, 3, new Vector3(0f, 18f, 0f));
        level.currentLevel = 3;
        Player.SetActive(true);
        Player.transform.SetParent(playerSphereAttach.transform, true);
        Player.transform.parent.gameObject.SetActive(true);
        Player.transform.position = new Vector3(0.0f, 18.0f, 0.0f);
        projectilePrefab.GetComponent<ProjectileScript>().enabled = true;

        turnEverythingOff(); 
        Sphere.SetActive(true);

        spawnManager.SpawnEnemies();

        SetHud(true);
    }

    public void cylinderLevel()
    {
        PrepareLevel(playerCylinderAttach, 2, new Vector3(0f, 13f, 0f));
        level.currentLevel = 2;
        Player.SetActive(true);
        Player.transform.SetParent(playerCylinderAttach.transform, true);
        Player.transform.parent.gameObject.SetActive(true);
        Player.transform.position = new Vector3(0.0f, 13.0f, 0.0f);
        projectilePrefab.GetComponent<ProjectileScript>().enabled = true;
        turnEverythingOff();
        Cylinder.SetActive(true);
        spawnManager.SpawnEnemies();

        SetHud(true);
    }

    public void planeLevel()
    {
        PrepareLevel(playerPlaneAttach,1 ,new Vector3 (0f,1f,0f));
        level.currentLevel = 1;
        Player.SetActive(true);
        Player.transform.SetParent(playerPlaneAttach.transform, true);
        Player.transform.parent.gameObject.SetActive(true);
        Player.transform.position = new Vector3(0.0f, 1.0f, 0.0f);
        projectilePrefab.GetComponent<ProjectileScript>().enabled = true;
        turnEverythingOff();
        Plane.SetActive(true);
        spawnManager.SpawnEnemies();

        SetHud(true);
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

    public void NextLevel()
    {
        level.currentLevel = 0;
        playerCylinderAttach.SetActive(false);
        playerSphereAttach.SetActive(false);
        playerPlaneAttach.SetActive(false);
        projectilePrefab.GetComponent<ProjectileScript>().enabled = false;

        SetHud(false);

        turnEverythingOff();
        levels.SetActive(true);
    }
}
