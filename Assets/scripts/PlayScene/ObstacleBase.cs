using UnityEngine;

public abstract class ObstacleBase : MonoBehaviour
{
    public abstract void OnHitPlayer(PlayerStats player);

    protected float baseSpeed;
    public float speed =3f;
    float speedMul = 1f;
    public float deadZone = -17f;

    private Rigidbody2D rb;

    protected virtual void Awake()
    {
        //rb = GetComponent<Rigidbody2D>();
        baseSpeed = speed;
        Debug.Log("Awake called, baseSpeed = " + baseSpeed + "speed" + speed);
    }

    void FixedUpdate()
    {
        transform.Translate(Vector3.left * baseSpeed * speedMul * Time.deltaTime);
    }

    void Update()
    {
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }

    bool triggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        PlayerStats player = other.GetComponentInParent<PlayerStats>();
        if (player == null) return;

        triggered = true;
        OnHitPlayer(player);
    }

        public void SetSpeedMultiplier(float mul)
    {
        speedMul = mul;
        Debug.Log($"Set speed = {baseSpeed}");
        Debug.Log($"Set mul = {mul}");
    }
}
