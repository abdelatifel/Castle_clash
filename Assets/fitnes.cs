using System.Collections.Generic;
using UnityEngine;

public class Fitness : MonoBehaviour
{
    public List<float> CalculateFitness(List<Enemy> enemies)
    {
        List<float> fitnessScores = new List<float>();

        foreach (var enemy in enemies)
        {
            float fitness = EvaluateEnemyFitness(enemy);
            fitnessScores.Add(fitness);
        }

        return fitnessScores;
    }

    private float EvaluateEnemyFitness(Enemy enemy)
    {
        float distanceTraveled = enemy.DistanceTraveled;
        float damageDealt = enemy.DamageDealt;
        float timeSurvived = enemy.TimeSurvived;

        float fitness = distanceTraveled * timeSurvived * damageDealt;
        return fitness;
    }
}
}
