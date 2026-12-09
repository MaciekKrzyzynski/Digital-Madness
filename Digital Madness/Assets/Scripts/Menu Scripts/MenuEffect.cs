using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.GraphicsBuffer;

public class MenuTextEffect : MonoBehaviour
{
    private InputSystem_Actions controls;
    private RectTransform objectHitBox;
    private bool hovering;
    public enum MenuAction
    {
        None,
        StartGame,
        Instructions,
        StartScreen,
        levels,
        Sphere,
        Cylinder, 
        Plane
    }
    public MenuAction menuAction;
    public AudioManager audioManager;
    private Vector3 originalScale;

    private float hoverScale = 1.1f;
    private float animationSpeed = 0.15f;
    public MenuManager menuManager;
    
    void Awake()
    {
        controls = new InputSystem_Actions();
        objectHitBox = GetComponent<RectTransform>();
    }

    void Start()
    {
        originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void Update()
    {
        Vector2 mousePos = controls.UI.Point.ReadValue<Vector2>();

        if (objectHitBox.rect.Contains(objectHitBox.InverseTransformPoint(mousePos)))
        {
            if(controls.UI.Click.WasPressedThisFrame()) 
            {
                OnPointerClick();
            };
            if (!hovering)
            {
                hovering = true;
                OnPointerEnter();
            }
        }
        else 
        {
            if (hovering)
            {
                OnPointerExit();
                hovering = false; 
            }
        }
    }


    public void OnPointerEnter()
    {
        Vector3 target = originalScale * hoverScale;
        StartCoroutine(ScaleAnimation(target));
    }

    public void OnPointerExit()
    {
        Vector3 target = originalScale;
        StartCoroutine(ScaleAnimation(target));
    }

    public void OnPointerClick()
    {
        Vector3 target = originalScale * 0.9f;
        StartCoroutine(ScaleAnimation(target));
        StartCoroutine(ClickBounce());
    }

    IEnumerator ScaleAnimation(Vector3 target)
    {
        Vector3 start = transform.localScale;
        float time = 0;

        while (time < animationSpeed)
        {
            time += Time.unscaledDeltaTime;
            transform.localScale = Vector3.Lerp(start, target, time / animationSpeed);
            yield return null;
        }

        transform.localScale = target;
    }

    IEnumerator ClickBounce()
    {
        audioManager.clickButton();
        //Shrink
        yield return new WaitForSecondsRealtime(0.1f);

        Vector3 target = originalScale * hoverScale;
        StartCoroutine(ScaleAnimation(target));
        switch (menuAction)
        {
            case MenuAction.StartGame:
                menuManager.game();
                break;

            case MenuAction.Instructions:
                menuManager.ShowInstructions();
                break;

            case MenuAction.StartScreen:
                menuManager.ShowMainMenu();
                break;

            case MenuAction.levels:
                menuManager.showLevels();
                break;

            case MenuAction.Sphere:
                menuManager.sphereLevel();
                audioManager.level2Music();
                break;

            case MenuAction.Cylinder:
                menuManager.cylinderLevel();
                audioManager.level3Music();
                break;

            case MenuAction.Plane:
                menuManager.planeLevel();
                audioManager.level1Music();
                break;
        }
    }
}
