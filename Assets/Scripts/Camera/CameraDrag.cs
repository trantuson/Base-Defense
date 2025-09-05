using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraDrag : MonoBehaviour
{
    //[SerializeField] private float dragSpeed = 5f;
    [SerializeField] private BoxCollider2D boundsCollider;
    private Vector3 dragOrigin;

    private Camera cam;
    private Vector3 minBounds;
    private Vector3 maxBounds;
    private float camHalfWidth;
    private float camHalfHeight;

    private void Start()
    {
        cam = Camera.main;

        Bounds bounds = boundsCollider.bounds;
        minBounds = bounds.min;
        maxBounds = bounds.max;

        camHalfHeight = cam.orthographicSize;
        camHalfWidth = camHalfHeight * cam.aspect;
    }
    private void Update()
    {
        if (GameOver.isGameOver == true) return;
        HandleDrag();
    }
    void HandleDrag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            dragOrigin = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -cam.transform.position.z));
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 currentPos = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -cam.transform.position.z));
            Vector3 difference = dragOrigin - currentPos;

            Vector3 newPos = cam.transform.position + difference;

            // Clamp camera trong box collider
            float clampedX = Mathf.Clamp(newPos.x, minBounds.x + camHalfWidth, maxBounds.x - camHalfWidth);
            float clampedY = Mathf.Clamp(newPos.y, minBounds.y + camHalfHeight, maxBounds.y - camHalfHeight);

            cam.transform.position = new Vector3(clampedX, clampedY, cam.transform.position.z);
        }
    }
}
