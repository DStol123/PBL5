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
    private List<float> lostnessScores;
    public CaveData CaveData;
    private int totalNodes;
    private int totalVisits;
    [SerializeField] private TimeRecorder timeRecorder;
    [SerializeField] private LostnessTracker lostnessTracker;

    private void Start()
    {
        fileName = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".csv";
        lostnessScores = new List<float>();
    }

    public void Initialize()
    {
        SetTotalNodes();
        InvokeRepeating("FullRecordingProcess", 10f, 10f);
    }

    private void FullRecordingProcess()
    {
        FillData();

        lostnessScores.Add(lostnessTracker.LostnessScore());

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
        var lines = new List<string> { "Visits,Nodes,Times,Time,Lostness" };

        int[] keysArray = histogram.Keys.ToArray();
        int[] valuesArray = histogram.Values.ToArray();

        if (histogram.Count > timeRecorder.Times.Count)
        {
            for (int i = 0; i >= histogram.Count; i++)
            {
                if (i > timeRecorder.Times.Count)
                {
                    lines.Add($"{keysArray[i]},{valuesArray[i]},,{i * 10f},{lostnessScores[i]}");
                    continue;
                }

                lines.Add($"{keysArray[i]},{valuesArray[i]},{timeRecorder.Times[i]},{i * 10f},{lostnessScores[i]}");
            }
        }

        else
        {
            for (int i = 0; i >= timeRecorder.Times.Count; i++)
            {
                if (i > keysArray.Length)
                {
                    lines.Add($",,{timeRecorder.Times[i]}");
                    continue;
                }

                lines.Add($"{keysArray[i]},{valuesArray[i]},{timeRecorder.Times[i]}");
            }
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
            int[] visits = histogram.Values.ToArray();

            for (int i = 0; i < visits.Length; i++)
            {
                result += histogram[visits[i]];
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

            int[] visits = histogram.Values.ToArray();
            int[] nodes = histogram.Keys.ToArray();

            for(int i = 0; i < visits.Length; i++)
            {
                if (visits[i] > 0) result += nodes[i];
            }

            return result;
        }
    }
}
