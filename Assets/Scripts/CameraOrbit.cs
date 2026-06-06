using UnityEngine;

// скрипт для движения камеры вокруг объекта
public class CameraOrbit : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField] private float orbitSpeed = 30f; // скорость вращения камеры
    [SerializeField] private float distance = 5f;
    [SerializeField] private float height = 2f;

    private float currentAngle = 0f;

    void Update()
    {
        if (target == null) return;

        currentAngle += orbitSpeed * Time.deltaTime;
        if (currentAngle >= 360f) currentAngle -= 360f;

        float rad = currentAngle * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(
            Mathf.Sin(rad) * distance,
            height,
            Mathf.Cos(rad) * distance
        );

        transform.position = target.position + offset;

        transform.LookAt(target.position);
    }
}
