using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class GeneticAlgorithmManager : MonoBehaviour
{
    public List<EnemyGenes> population;
    public int populationSize = 10;
    public FitnessEvaluator fitnessEvaluator;
    public List<Enemy> currentEnemies;

    void Start()
    {
        InitializePopulation();
    }

    void InitializePopulation()
    {
        population = new List<EnemyGenes>();
        for (int i = 0; i < populationSize; i++)
        {
            population.Add(new EnemyGenes());
        }
    }

    public void EvolvePopulation()
    {
        List<float> fitnessScores = fitnessEvaluator.CalculateFitness(currentEnemies);
        List<EnemyGenes> parents = SelectParents(fitnessScores);
        CrossoverAndMutation(parents);
    }

    private List<EnemyGenes> SelectParents(List<float> fitnessScores)
    {
        List<EnemyGenes> selectedParents = new List<EnemyGenes>();

        List<int> indices = fitnessScores.Select((score, idx) => idx)
                          .OrderByDescending(idx => fitnessScores[idx])
                          .Take(populationSize / 2)
                          .ToList();

        foreach (int index in indices)
        {
            selectedParents.Add(population[index]);
        }

        return selectedParents;
    }

    private void CrossoverAndMutation(List<EnemyGenes> parents)
    {
        population.Clear();

        while (population.Count < populationSize)
        {
            int parent1Index = Random.Range(0, parents.Count);
            int parent2Index = Random.Range(0, parents.Count);

            EnemyGenes parent1 = parents[parent1Index];
            EnemyGenes parent2 = parents[parent2Index];

            float newSpeed = Random.value > 0.5f ? parent1.speed : parent2.speed;
            float newHealth = Random.value > 0.5f ? parent1.health : parent2.health;
            float newResistance = Random.value > 0.5f ? parent1.resistance : parent2.resistance;

            if (Random.value < 0.05f) newSpeed += Random.Range(-0.5f, 0.5f);
            if (Random.value < 0.05f) newHealth += Random.Range(-10f, 10f);
            if (Random.value < 0.05f) newResistance += Random.Range(-0.05f, 0.05f);

            population.Add(new EnemyGenes(newSpeed, newHealth, newResistance));
        }
    }
}