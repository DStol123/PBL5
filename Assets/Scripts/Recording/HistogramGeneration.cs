using NUnit.Framework.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HistogramGeneration : MonoBehaviour
{
    private string fileName;
    private Dictionary<int, int> histogram; //Times Visited: Occurrences
    public List<float> visitationConcentrationScores;
    public List<float> revisitationScores;
    public List<float> unfinishedExplorationScores;
    public List<float> giniScores;
    private List<float> lostnessScores;
    public List<float> lostnessGiniScores;
    public CaveData CaveData;
    private int totalNodes;
    private int totalVisits;
    [SerializeField] private TimeRecorder timeRecorder;
    [SerializeField] private LostnessTracker lostnessTracker;

    private void Start()
    {
        fileName = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".csv";
        lostnessScores = new List<float>();
        visitationConcentrationScores = new List<float>();
        revisitationScores = new List<float>();
        unfinishedExplorationScores = new List<float>();
        giniScores = new List<float>();
        lostnessGiniScores = new List<float>();
    }

    public void Initialize()
    {
        SetTotalNodes();
        InvokeRepeating("FullRecordingProcess", 10f, 10f);
    }

    public void FullRecordingProcess()
    {
        FillData();

        lostnessScores.Add(lostnessTracker.LostnessScore());

        lostnessGiniScores.Add(lostnessTracker.LostnessGiniScore());

        RecordToCSV();
    }

    public void FillData()
    {
        if (CaveData == null || CaveData.activeNodes == null) return;

        histogram = new Dictionary<int, int>();

        foreach(Node node in CaveData.activeNodes)
        {
            if (!node.active) continue;

            int timesVisited = node.timesVisited;

            if (histogram.ContainsKey(timesVisited))
            {
                histogram[timesVisited]++;
                continue;
            }

            histogram.Add(timesVisited, 1);
        }

        int maxValue = MaxValue();

        for(int i = 0; i <= maxValue; i++)
        {
            if (histogram.ContainsKey(i)) continue;

            histogram.Add(i, 0);
        }
    }

    public void RecordToCSV()
    {
        var lines = new List<string>
    {
        "Visits,Nodes,Times,Time,Lostness,Visit Concentration,Revisitation,Unfinished Exploration,Gini,Lostness Gini"
    };

        int[] keysArray = histogram.Keys.OrderBy(k => k).ToArray();

        int rowCount = Mathf.Max(
            histogram.Count,
            timeRecorder.Times.Count,
            lostnessScores.Count,
            visitationConcentrationScores.Count,
            revisitationScores.Count,
            unfinishedExplorationScores.Count,
            giniScores.Count,
            lostnessGiniScores.Count
        );

        for (int i = 0; i < rowCount; i++)
        {
            string visits = i < keysArray.Length
                ? keysArray[i].ToString() : "";

            string nodes = i < keysArray.Length
                ? histogram[keysArray[i]].ToString() : "";

            string times = i < timeRecorder.Times.Count
                ? timeRecorder.Times[i].ToString() : "";

            string time = i < lostnessScores.Count
                ? ((i + 1) * 10f).ToString() : "";

            string lostness = i < lostnessScores.Count
                ? lostnessScores[i].ToString() : "";

            string visitConcentration = i < visitationConcentrationScores.Count
                ? visitationConcentrationScores[i].ToString() : "";

            string revisitation = i < revisitationScores.Count
                ? revisitationScores[i].ToString() : "";

            string unfinishedExploration = i < unfinishedExplorationScores.Count
                ? unfinishedExplorationScores[i].ToString() : "";

            string gini = i < giniScores.Count
                ? giniScores[i].ToString() : "";

            string lostnessGini = i < lostnessGiniScores.Count
                ? lostnessGiniScores[i].ToString() : "";

            lines.Add($"{visits},{nodes},{times},{time},{lostness},{visitConcentration},{revisitation},{unfinishedExploration},{gini},{lostnessGini}");
        }

        File.WriteAllLines(fileName, lines);
    }

    private void SetTotalNodes()
    {
        int result = 0;

        for (int i = 0; i < CaveData.activeNodes.Count; i++)
        {
            if (CaveData.activeNodes[i].active) result++;
        }

        totalNodes = result;
    }

    private int MaxValue()
    {
        int maxValue = 0;

        foreach(int value in histogram.Keys)
        {
            if (value <= maxValue) continue;

            maxValue = value;
        }

        return maxValue;
    }

    public float VisitsProportion(Node node)
    {
        return (float)node.timesVisited / (float)totalVisits;
    }

    public int TotalNodes
    {
        get { return totalNodes; }
    }

    public int TotalVisits
    {
        get 
        {
            int result = 0;
            int[] visits = histogram.Keys.ToArray();
            int[] nodes = histogram.Values.ToArray();

            for (int i = 0; i < visits.Length; i++)
            {
                result += visits[i] * nodes[i];
            }

            totalVisits = result;

            return result;
        }
    }

    public int TotalVisitedNodes
    {
        get
        {
            int result = 0;

            int[] visits = histogram.Keys.ToArray();
            int[] nodes = histogram.Values.ToArray();

            for(int i = 0; i < visits.Length; i++)
            {
                if (visits[i] > 0) result += nodes[i];
            }

            return result;
        }
    }
}
