using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 1f;          // tốc độ riêng của layer
    float spriteWidth;  // chiều dài sprite theo X

    void Start()
    {
        if (transform.childCount < 2) return;

        var sr = transform.GetChild(0).GetComponent<SpriteRenderer>();
        spriteWidth = sr.bounds.size.x; // đã tính scale
                    Debug.Log($"spriteWidth = {spriteWidth}");
    }
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        // lấy child đầu tiên
        Transform first = transform.GetChild(0);
        Transform last = transform.GetChild(transform.childCount - 1);


        // nếu child đầu tiên đi ra khỏi màn hình
        if (first.position.x <= -spriteWidth)
        {
            first.position = new Vector3(
                last.position.x + spriteWidth,
                first.position.y,
                first.position.z
            );

            first.SetAsLastSibling();

        }
    }
}
