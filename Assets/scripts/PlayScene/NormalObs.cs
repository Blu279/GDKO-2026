using UnityEngine;

public class NormalObstacle : ObstacleBase
{
    public int damage = 1;

    public override void OnHitPlayer(PlayerStats player)
    {
        player.TakeDamage(damage);
    }
}

