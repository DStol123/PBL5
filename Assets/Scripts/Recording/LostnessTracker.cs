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

        return combinedScore + (1 - combinedScore) * UnfinishedExplorationScore();
    }

    private float VisitationDistribution()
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

        return 1f + summation / Mathf.Log(totalVisitedNodes);
    }

    private float RevisitationScore()
    {
        return 1 - (float)histogramGenerator.TotalVisitedNodes / (float)histogramGenerator.TotalVisits;
    }
    
    private float UnfinishedExplorationScore()
    {
        if (huntManager.ObjectsToFind == 0 || histogramGenerator.TotalNodes == 0) return 0f;
        return (1f - huntManager.ObjectsFound / huntManager.ObjectsToFind) * (1f - histogramGenerator.TotalVisitedNodes / histogramGenerator.TotalNodes);
    }

    private float CombinedScore()
    {
        return 0.5f * (VisitationDistribution() + RevisitationScore());
    }
}
