using UnityEngine;

public class WeaponShowcase : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Speed of rotation in degrees per second.")]
    public float rotationSpeed = 50f;

    [Tooltip("Axis around which the weapon will rotate.")]
    public Vector3 rotationAxis = Vector3.up;

    void Update()
    {
        // Rotate the GameObject around the specified axis at a given speed
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);
    }
}
