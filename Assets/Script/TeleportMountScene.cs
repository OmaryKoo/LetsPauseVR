using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportMountScene : MonoBehaviour
{
    private Coroutine waitCoroutine;

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //코루틴 시작(2초후 이동)
            waitCoroutine = StartCoroutine(waitAndTeleport());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //트리거에서 벗어나면 코루틴 취소
            if (waitCoroutine != null)
            {
                StopCoroutine(waitCoroutine);
                waitCoroutine = null;
            }
        }
    }

    private System.Collections.IEnumerator waitAndTeleport()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("MountainScene");

    }
}
