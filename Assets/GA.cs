using System.Collections.Generic;
using UnityEngine;

public class GeneticAlgorithm
{
    private int populationSize;
    private int chromosomeLength;
    private double crossoverRate;
    private double mutationRate;

    private List<EnemyStats> population;

    public GeneticAlgorithm(int populationSize, int chromosomeLength, double crossoverRate, double mutationRate)
    {
        this.populationSize = populationSize;
        this.chromosomeLength = chromosomeLength;
        this.crossoverRate = crossoverRate;
        this.mutationRate = mutationRate;
        InitializePopulation();
    }

    public void InitializePopulation()
    {
        population = new List<EnemyStats>();
        for (int i = 0; i < populationSize; i++)
        {
            EnemyStats stats = new EnemyStats(
                speed: Random.Range(0.2f, 0.7f), // Adjusted speed range for slower enemies
                maxHitPoints: Random.Range(1, 10) // Random health
            );
            population.Add(stats);
        }
    }

    public float CalculateFitness(EnemyStats enemy)
    {
        // Adjust this calculation to fit your game's requirements
        return enemy.speed + enemy.maxHitPoints; // Example fitness calculation
    }

    public EnemyStats SelectParent(List<float> fitnessScores)
    {
        float totalFitness = 0;
        foreach (var fitness in fitnessScores)
        {
            totalFitness += fitness;
        }

        float randomPoint = Random.Range(0f, totalFitness);
        float cumulativeFitness = 0;

        for (int i = 0; i < fitnessScores.Count; i++)
        {
            cumulativeFitness += fitnessScores[i];
            if (cumulativeFitness >= randomPoint)
            {
                return population[i]; // Return selected parent
            }
        }

        return population[population.Count - 1]; // Fallback
    }

    public (EnemyStats, EnemyStats) Crossover(EnemyStats parent1, EnemyStats parent2)
    {
        // Crossover logic; simple average method
        EnemyStats offspring1 = new EnemyStats(
            speed: (parent1.speed + parent2.speed) / 2,
            maxHitPoints: (parent1.maxHitPoints + parent2.maxHitPoints) / 2
        );

        EnemyStats offspring2 = new EnemyStats(
            speed: (parent1.speed + parent2.speed) / 2,
            maxHitPoints: (parent1.maxHitPoints + parent2.maxHitPoints) / 2
        );

        return (offspring1, offspring2);
    }

    public EnemyStats Mutate(EnemyStats enemy)
    {
        // Example mutation for speed
        if (Random.value < (float)mutationRate)
        {
            enemy.speed += Random.Range(-0.1f, 0.1f); // Adjusted mutation range for speed
        }

        // Example mutation for maxHitPoints
        if (Random.value < (float)mutationRate)
        {
            enemy.maxHitPoints += Random.Range(-1, 2); // Range is -1 to 1
        }

        return enemy;
    }

    public List<EnemyStats> GetPopulation() => population;

    public List<EnemyStats> GetInitialPopulation() => population; // Optional, if you want to track initial population

    public void ReplacePopulation(List<EnemyStats> newPopulation)
    {
        population = newPopulation; // Replace the current population
    }
}
