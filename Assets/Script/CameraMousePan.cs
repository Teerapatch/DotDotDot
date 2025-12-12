using UnityEngine;

public class CameraMousePan : MonoBehaviour
{
    public float range = 3f;
    public float smooth = 5f;

    void Update()
    {
        var m = Camera.main.ScreenToViewportPoint(Input.mousePosition);
        m -= new Vector3(.5f, .5f);
        var target = new Vector3(m.x * range, m.y * range, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * smooth);
    }
}
