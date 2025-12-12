using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngredientIconDrag : MonoBehaviour
{
    public Ingredient ingredient;
    public int amountPerDrop = 1;

    public MixerController mixer;

    private Vector3 startPosition;
    private bool isDragging = false;
    private float zOffset;
    private SpriteRenderer sr;

    private void Start()
    {
        startPosition = transform.position;
        zOffset = transform.position.z;
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnMouseDown()
    {
        isDragging = true;
    }

    private void OnMouseDrag()
    {
        sr.sortingOrder = 5;

        if (!isDragging) return;

        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -Camera.main.transform.position.z + zOffset;

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        worldPos.z = zOffset;

        transform.position = worldPos;
    }

    private void OnMouseUp()
    {
        sr.sortingOrder = 2;

        if (!isDragging) return;
        isDragging = false;

        Vector2 dropPoint = transform.position;

        if (mixer != null && mixer.IsPointInside(dropPoint))
        {
            mixer.AddIngredient(ingredient, amountPerDrop);
        }

        transform.position = startPosition;
    }
}
