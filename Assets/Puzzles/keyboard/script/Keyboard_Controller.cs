using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using TMPro;
using UnityEngine;

namespace keyboard
{
    public class Keyboard_Controller : MonoBehaviour
    {

        [SerializeField]
        private GameObject[] buttons;
        public Camera cam;
        public TextMeshPro TextScreen;
        [SerializeField]
        private string Correct_password = "1234", Lock = "Lock", Unlock = "Unlock";
        [Range(4, 10)]
        [SerializeField]
        private int CharRange = 4;
        [Header("Color")]
        public Color Correct = Color.green, Inccorect = Color.red;

        // Cleaning button

        public GameObject ButtonC;

        //variables for sounds
        public AudioClip[] AudioClip = new AudioClip[3];
        internal AudioSource audioSource;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            TextScreen = GetComponentInChildren<TextMeshPro>();
            ButtonC.name = "Clear";
            audioSource.clip = AudioClip[0];

        }

        private void Update()
        {
            //Interaction between the screen image and the keyboard

            if (Input.GetMouseButtonDown(0))
            {
                Ray ray = cam.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit1;

                if (Physics.Raycast(ray, out hit1))
                {
                    if (hit1.collider)
                    {
                        hit1.collider.GetComponent<Button>().Acction();

                        audioSource.Play();
                    }
                }
            }
            //Check the maximum number of characters on screen
            if (TextScreen.text.Length == CharRange)
            {
                DisableButtons(true);
            }

        }
        //Check if the password is correct or not
        public void Check_Password()
        {
            DisableButtons(true);
            if (TextScreen.text == Correct_password)
            {
                audioSource.clip = AudioClip[2];
                audioSource.Play();
                TextScreen.ClearMesh();
                TextScreen.text = Unlock;
                TextScreen.color = Correct;
                ButtonC.GetComponent<MeshCollider>().enabled = false;

            }
            else
            {
                audioSource.clip = AudioClip[1];
                audioSource.Play();
                TextScreen.ClearMesh();
                TextScreen.text = Lock;
                TextScreen.color = Inccorect;
            }
        }

        // Desactiva los botones 
        public void DisableButtons(bool Acction)
        {
            foreach (var item in buttons)
            {
                item.GetComponent<Button>().Enabled = Acction;
            }
        }



    }

}
