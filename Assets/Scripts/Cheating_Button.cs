using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Cheating_Button : MonoBehaviour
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
        SceneManager.LoadScene("Cheating Duel");
        
    }
}
