using UnityEngine;

public class SpinPropeller : MonoBehaviour
{
    public float spinRotationSpeed = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, spinRotationSpeed);
    }
}
