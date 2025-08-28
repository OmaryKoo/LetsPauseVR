using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class PlayMusicLP : MonoBehaviour
{
    public XRSocketInteractor socket;
    public AudioSource audioSource; // RecordDeck에 붙은 AudioSource
    public AudioClip track; //재생곡

    void OnEnable()
    {
        socket.selectEntered.AddListener(OnRecordPlaced);
        socket.selectExited.AddListener(OnRecordRemoved);
    }

    void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnRecordPlaced);
        socket.selectExited.RemoveListener(OnRecordRemoved);
    }

    //LP가 소켓에 들어갔을 때 실행
    void OnRecordPlaced(SelectEnterEventArgs args)
    {
        if (audioSource == null || track == null) return;

        audioSource.clip = track;
        audioSource.loop = false;
        audioSource.Play();
    }

    //LP가 소켓에서 빠졌을 때 실행
    void OnRecordRemoved(SelectExitEventArgs args)
    {
        if (audioSource == null) return;

        audioSource.Stop();
        audioSource.clip = null;
    }


   
}
