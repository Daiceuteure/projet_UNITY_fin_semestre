#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MovementTracker : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] Transform Target;

    [Header("Options")]
    [SerializeField] float MaxPoint = 75f;

    [Header("Colors")]

    [SerializeField] Color MovementColor = Color.cyan;

    List<Vector3> points = new List<Vector3>();

    void Update()
    {
        points.Add(Target.transform.position);

        //if (points.Count > MaxPoint) points.RemoveAt(0);

        DrawCurve();
    }

    void DrawCurve()
    {
        if (points.Count >= 2)
        {
            for (int i = 0; i < points.Count - 1; i++)
            {
                Debug.DrawLine(points[i], points[i + 1], MovementColor);
            }
        }
    }
}
#endif
