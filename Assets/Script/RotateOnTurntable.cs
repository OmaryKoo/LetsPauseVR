using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class RotateOnTurntable : MonoBehaviour
{
    public float rotationSpeed = 100f; //초당 회전 속도
    private bool isOnTurntable;

    void Update()
    {
        if (isOnTurntable)
        {
            //자식만 회전
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Turntable"))
        {
            isOnTurntable = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Turntable"))
        {
            isOnTurntable = false;
        }
    }
}
