using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Vertical Clamp")]
    public float minY = -4f;
    public float maxY = 4f;

    void Update()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        float input = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            input = 1f;
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            input = -1f;

        float newY = transform.position.y + input * moveSpeed * Time.deltaTime;

        // 🔒 Giới hạn trong khoảng cho phép
        newY = Mathf.Clamp(newY, minY, maxY);

        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );
    }
}
