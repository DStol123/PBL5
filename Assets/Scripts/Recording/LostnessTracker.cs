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

        return combinedScore * (1f + (1f - combinedScore) * UnfinishedExplorationScore(true));
    }

    public float LostnessGiniScore()
    {
        float combinedScore = CombinedGini();

        return combinedScore * (1f + (1f -combinedScore) * UnfinishedExplorationScore(false));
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

    public float RevisitationScore(bool record)
    {
        float result = 1 - (float)histogramGenerator.TotalVisitedNodes / (float)histogramGenerator.TotalVisits;

        if(record) histogramGenerator.revisitationScores.Add(result);

        return result;
    }

    public float Gini()
    {
        Node[] activeNodes = histogramGenerator.CaveData.activeNodes.ToArray();

        float result = 0f;

        float num = 0f;

        float denom = 0f;

        for(int i = 0; i < activeNodes.Length; i++)
        {
            if (activeNodes[i].timesVisited == 0) continue;

            for(int j = 0; j < activeNodes.Length; j++)
            {
                if (activeNodes[j].timesVisited == 0) continue;

                num += (float)Mathf.Abs(activeNodes[i].timesVisited - activeNodes[j].timesVisited);
            }

            denom += (float)activeNodes[i].timesVisited;
        }

        denom *= 2f * histogramGenerator.TotalVisitedNodes;

        if (denom <= float.Epsilon)
        {
            histogramGenerator.giniScores.Add(0f);
            return 0f;
        }

        result = Mathf.Min(num / denom, 1f);

        histogramGenerator.giniScores.Add(result);

        return result;
    }
    
    public float UnfinishedExplorationScore(bool record)
    {
        if (huntManager.ObjectsToFind == 0 || histogramGenerator.TotalNodes == 0)
        {
            histogramGenerator.unfinishedExplorationScores.Add(0f);

            return 0f;
        }

        float result = (1f - (float)huntManager.ObjectsFound / (float)huntManager.ObjectsToFind) * 
            (1f - (float)histogramGenerator.TotalVisitedNodes / (float)histogramGenerator.TotalNodes);

        if(record) histogramGenerator.unfinishedExplorationScores.Add(result);

        return result;
    }

    public float CombinedScore()
    {
        return 0.5f * (VisitationDistribution() + RevisitationScore(true));
    }

    public float CombinedGini()
    {
        return 0.5f * (Gini() + RevisitationScore(false));
    }
}
