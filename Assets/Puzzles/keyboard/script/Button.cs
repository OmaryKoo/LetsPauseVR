using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


namespace keyboard
{

    public class Button : MonoBehaviour
    {
        public bool Enabled = false;
        public int number;
        [SerializeField]
        private string key;
        public Keyboard_Controller Controller;

       //Locate the keyboard driver
        private void Awake()
        {
            Controller = GetComponentInParent<Keyboard_Controller>();
        }


        public void Acction()
        {
            //Identifies whether it is a number or a function
            if (String.IsNullOrEmpty(key))
            {
                if (Enabled == false)
                {
                    Controller.TextScreen.text = Controller.TextScreen.text + number.ToString();
                }
            }
            else
            {
                switch (key)
                {
                    case "C":
                        Controller.TextScreen.text = "";
                        Controller.TextScreen.color = Controller.Correct;
                        Controller.DisableButtons(false);
                        Controller.audioSource.clip = Controller.AudioClip[0];
                        break;

                    case "OK":
                        Controller.Check_Password();
                        break;
                    default:
                        break;
                }
            }

        }

    }
}