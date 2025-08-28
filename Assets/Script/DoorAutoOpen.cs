using UnityEngine;

public class DoorAutoOpen : MonoBehaviour
{
    public Animator door;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            door.SetBool("IsOpen", false); //트리거 안으로 들어오면 열림
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            door.SetBool("IsOpen", true); //트리거 나가면 닫힘
        }
    }
}
