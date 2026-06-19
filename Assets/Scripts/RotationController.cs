using UnityEngine;

public class RotationController : MonoBehaviour
{
    public Vector3 RotationVector;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(RotationVector * Time.deltaTime);
    }
}
