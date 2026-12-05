using UnityEngine;

public class FollowPlayerMod : MonoBehaviour
{
    public GameObject plane;
    public Vector3 offset = new Vector3(0, 3, -7);

    void LateUpdate()
    {
        transform.position = plane.transform.position + offset;
    }
}
