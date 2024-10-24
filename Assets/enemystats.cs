[System.Serializable]
public class EnemyStats
{
    public float speed;
    public int maxHitPoints;

    public EnemyStats(float speed, int maxHitPoints)
    {
        this.speed = speed;
        this.maxHitPoints = maxHitPoints;
    }
}

