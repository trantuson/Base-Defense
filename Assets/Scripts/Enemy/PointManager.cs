using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointManager : MonoBehaviour
{
    [System.Serializable]
    public class Point
    {
        public Transform[] points;
    }

    public static PointManager Instance;
    public List<Point> allPoint = new List<Point>();
    private void Start()
    {
        Instance = this;
    }
}
