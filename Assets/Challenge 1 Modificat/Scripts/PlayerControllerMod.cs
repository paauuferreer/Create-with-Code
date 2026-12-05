using UnityEngine;

public class PlayerControllerMod : MonoBehaviour
{
    public float speed = 15.0f;
    public float pitchSpeed = 80.0f;
    public float yawSpeed = 60.0f;
    public float rollSpeed = 80.0f;

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");

        float roll = 0;
        if (Input.GetKey(KeyCode.Q)) roll = 1;
        if (Input.GetKey(KeyCode.E)) roll = -1;

        transform.Rotate(Vector3.right * pitchSpeed * vertical * Time.deltaTime);
        transform.Rotate(Vector3.up * yawSpeed * horizontal * Time.deltaTime);
        transform.Rotate(Vector3.forward * rollSpeed * roll * Time.deltaTime);
    }
}
