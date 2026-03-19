using UnityEngine;

public class Rotator : MonoBehaviour
{
    public Vector3 baseRotationSpeed = new Vector3(15f, 30f, 45f);
    public Vector3 amplitude = new Vector3(10f, 20f, 10f);
    public Vector3 frequency = new Vector3(0.5f, 0.8f, 0.3f);
    public Vector3 phaseOffset = new Vector3(0f, 1f, 2f); // Different starting phases per axis

    private float t;

    void Update()
    {
        t += Time.deltaTime;

        float x = baseRotationSpeed.x + Mathf.Sin(t * frequency.x + phaseOffset.x) * amplitude.x;
        float y = baseRotationSpeed.y + Mathf.Sin(t * frequency.y + phaseOffset.y) * amplitude.y;
        float z = baseRotationSpeed.z + Mathf.Sin(t * frequency.z + phaseOffset.z) * amplitude.z;

        //transform.Rotate(new Vector3(x, y, z) * Time.deltaTime);
        //transform.Rotate(new Vector3(x, y, z) * Time.deltaTime, Space.Self);
        transform.Rotate(new Vector3(x, y, z) * Time.deltaTime, Space.World);


    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + transform.up);
    }

    //void Update()
    //{
    //    // Rotate the object on X, Y, and Z axes by specified amounts, adjusted for frame rate.
    //    transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);
    //}
}
