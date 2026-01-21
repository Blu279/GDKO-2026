using UnityEngine;

public class PlayerColliderSetup : MonoBehaviour
{
    public PlayerColliderData colliderData;
    public BoxCollider2D col;

    Vector2 baseSize;
    Vector2 baseOffset;

    void Awake()
    {
        baseSize.x = 1f;
        baseSize.y = 0.65f;
        baseOffset = col.offset;

        ApplyCustomize();
    }

    void ApplyCustomize()
    {
        float mul = colliderData.colliderHeightMultiplier;
        Debug.Log("mul"+ mul);

        col.size = new Vector2(
            baseSize.x,
            baseSize.y * mul
        );

        col.offset = new Vector2(
            baseOffset.x,
            baseOffset.y * mul
        );
    }
}
