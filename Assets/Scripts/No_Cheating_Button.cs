using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class NoCheatingButton : MonoBehaviour
{
   
   
    Button button;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        button = GetComponent<Button>();
        
        button.onClick.AddListener(ButtonClick);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   public void ButtonClick()
    {
        SceneManager.LoadScene("No Cheating Duel");
    }
    
}
