using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ServeZone : MonoBehaviour
{
    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    public bool IsPointInside(Vector2 worldPoint)
    {
        return col != null && col.OverlapPoint(worldPoint);
    }
}
