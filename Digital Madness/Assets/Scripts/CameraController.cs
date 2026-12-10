using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;

    public float height = 10f;
    public float distance = 0.001f;
    public Level level;
    private Vector3 offset = Vector3.zero;
    private Vector3 previous = Vector3.zero;
    float prevLevel;
    void LateUpdate()
    {
        if (prevLevel != level.currentLevel)
        {
            offset = Vector3.zero;
            previous = Vector3.zero;
        }

        // position = above + behind, in the player's local frame
        if (player != null)
        {
            Vector3 targetPos = player.parent.position + player.up * height - player.parent.forward * distance;

            transform.position = targetPos;
            transform.LookAt(player.position, player.up);
            if (level.currentLevel == 2 || level.currentLevel == 1) // add a rotation view effect for some levels
            {
                offset.x += previous.x - player.parent.position.x;
                offset.x = Mathf.Clamp(offset.x, -1.2f, 1.2f);
                transform.Rotate(0f, -offset.x * 4.583f, 0f, Space.Self);

            }
            if (level.currentLevel == 1)
            {
                offset.z += previous.z - player.parent.position.z;
                offset.z = Mathf.Clamp(offset.z, -1.2f, 1.2f);
                transform.Rotate(offset.z * 4.583f, 0f, 0f, Space.Self);
            }

            prevLevel = level.currentLevel;
            previous = player.parent.position;
        }
    }
}