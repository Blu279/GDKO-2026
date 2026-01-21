using UnityEngine;

[CreateAssetMenu(fileName = "PlayerColliderData", menuName = "Scriptable Objects/PlayerColliderData")]
public class PlayerColliderData : ScriptableObject
{
    [Header("Source Customize Scene")]
    public int floorIndex; // 1F, 2F, 3F

    [Header("Collider Scale")]
    public float colliderHeightMultiplier = 1f;
}
