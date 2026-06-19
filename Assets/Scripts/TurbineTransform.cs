using UnityEngine;
using UnityEngine.EventSystems;

public class TurbineTransform : MonoBehaviour
{
    private float rotationSpeed = 0.2f;
    private float moveSpeed = 0.001f;
    private float scaleSpeed = 0.005f;

    void Update()
    {
        if (Input.touchCount == 0)
            return;

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
            return;

        // ONE FINGER → MOVE
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                Vector3 move = new Vector3(
                    touch.deltaPosition.x * moveSpeed,
                    0,
                    touch.deltaPosition.y * moveSpeed
                );

                transform.Translate(move, Space.World);
            }
        }

        // TWO FINGERS → SCALE + ROTATE
        if (Input.touchCount == 2)
        {
            Touch t1 = Input.GetTouch(0);
            Touch t2 = Input.GetTouch(1);

            // FIXED SCALE CALCULATION
            Vector2 prevPos1 = t1.position - t1.deltaPosition;
            Vector2 prevPos2 = t2.position - t2.deltaPosition;

            float prevDist = (prevPos1 - prevPos2).magnitude;
            float currDist = (t1.position - t2.position).magnitude;

            float diff = currDist - prevDist;

            Vector3 newScale = transform.localScale + Vector3.one * diff * scaleSpeed;
            newScale = Vector3.Max(newScale, Vector3.one * 0.1f);
            newScale = Vector3.Min(newScale, Vector3.one * 3f);

            transform.localScale = newScale;

            // ROTATE
            Vector2 delta = t1.deltaPosition;
            transform.Rotate(0, -delta.x * rotationSpeed, 0);
        }
    }
}