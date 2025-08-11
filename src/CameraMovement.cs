using UnityEngine;
public class CameraMovement : MonoBehaviour
{
    [SerializeField] GameObject player;
    private void Update()
    {
        if (player != null)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, player.transform.position.z + 0);
        }
    }
}