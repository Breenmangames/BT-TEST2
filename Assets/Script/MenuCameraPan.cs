using UnityEngine;

public class MenuCameraPan : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float secondsEachWay = 10f;

    private float elapsed;

    private void Start()
    {
        if (pointA != null)
            transform.SetPositionAndRotation(pointA.position, pointA.rotation);
    }

    private void LateUpdate()
    {
        if (pointA == null || pointB == null)
            return;

        elapsed += Time.deltaTime / Mathf.Max(secondsEachWay, 0.01f);

        float pingPong = Mathf.PingPong(elapsed, 1f);
        float t = Mathf.SmoothStep(0f, 1f, pingPong);

        transform.SetPositionAndRotation(
            Vector3.Lerp(pointA.position, pointB.position, t),
            Quaternion.Slerp(pointA.rotation, pointB.rotation, t)
        );
    }
}
