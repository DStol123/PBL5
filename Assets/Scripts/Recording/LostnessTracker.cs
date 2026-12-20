using UnityEngine;

public class LostnessTracker : MonoBehaviour
{
    [SerializeField] HistogramGeneration histogramGenerator;
    [SerializeField] HuntManager huntManager;

    private int totalNodes;
    private int totalVisitedNodes;

    public float LostnessScore()
    {
        float combinedScore = CombinedScore();

        return combinedScore * (1f + (1f - combinedScore) * UnfinishedExplorationScore());
    }

    public float VisitationDistribution()
    {
        totalVisitedNodes = histogramGenerator.TotalVisitedNodes;

        int totalVisits = histogramGenerator.TotalVisits;

        if (totalVisitedNodes <= 1) return 0f;

        Node[] activeNodes = histogramGenerator.CaveData.activeNodes.ToArray();

        float summation = 0f;

        for (int i = 0; i < activeNodes.Length; i++)
        {
            if (!activeNodes[i].active || activeNodes[i].timesVisited == 0) continue;

            float proportion = histogramGenerator.VisitsProportion(activeNodes[i]);

            summation += proportion * Mathf.Log(proportion);
        }

        float result = 1f + summation / Mathf.Log(totalVisitedNodes);

        histogramGenerator.visitationConcentrationScores.Add(result);

        return result;
    }

    public float RevisitationScore()
    {
        float result = 1 - (float)histogramGenerator.TotalVisitedNodes / (float)histogramGenerator.TotalVisits;

        histogramGenerator.revisitationScores.Add(result);

        return result;
    }
    
    public float UnfinishedExplorationScore()
    {
        if (huntManager.ObjectsToFind == 0 || histogramGenerator.TotalNodes == 0)
        {
            histogramGenerator.unfinishedExplorationScores.Add(0f);

            return 0f;
        }

        float result = (1f - (float)huntManager.ObjectsFound / (float)huntManager.ObjectsToFind) * 
            (1f - (float)histogramGenerator.TotalVisitedNodes / (float)histogramGenerator.TotalNodes);

        histogramGenerator.unfinishedExplorationScores.Add(result);

        return result;
    }

    public float CombinedScore()
    {
        return 0.5f * (VisitationDistribution() + RevisitationScore());
    }
}
