using TMPro;
using UnityEngine;

public class KeypadManager : MonoBehaviour
{
    public TMP_Text passwordScreen;
    public string correctCode = "0426";
    public Animator doorAnimator;
    public float openTime = 3.0f;

    string currentInput = "";
    bool isOpen = false;

    public void RefreshScreen()
    {
        passwordScreen.text = currentInput ?? "";
    }


    public void AddDigit(string digit)
    {
        if (currentInput == null) currentInput = "";
        if (currentInput.Length < correctCode.Length)
        {
            currentInput += digit;
            RefreshScreen();
        }
    }

    void ClearInput()
    {
        currentInput = "";
        RefreshScreen();
    }

    public void CheckCode()
    {
        if (currentInput == correctCode)
        {
            Debug.Log("Success");
            OpenDoor();
            ClearInput();
        }
        else
        {
            Debug.Log("Fail");
            ClearInput();
        }
    }

    public void OpenDoor()
    {
        if (!isOpen)
        {
            doorAnimator.SetBool("IsOpen", true);
            isOpen = true;
            Invoke("CloseDoor", openTime);
        }
    }

    public void CloseDoor()
    {
        if (isOpen)
        {
            doorAnimator.SetBool("IsOpen", false);
            isOpen = false;
        }
    }

}
