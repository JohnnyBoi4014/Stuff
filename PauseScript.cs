using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PauseScript : MonoBehaviour
{

    public static bool gameIsPaused = false;

    public bool isPaused;

    public GameObject pauseMenuUI;

    public TextMeshProUGUI padInput;

    public DoorScript door;
    
    // Start is called before the first frame update
    void Start()
    {
        gameIsPaused = false;
        padInput.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKey(KeyCode.P))
        //{
        //    Pause();
        //}
        isPaused = gameIsPaused;
    }

    public void Resume()
    {
        Cursor.lockState = CursorLockMode.Locked;
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        gameIsPaused = false;
    }

    public void Pause()
    {
        Cursor.lockState = CursorLockMode.None;
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        gameIsPaused=true;
    }

    public void input1()
    {
        padInput.text += "1";
    }
    public void input2()
    {
        padInput.text += "2";
    }
    public void input3()
    {
        padInput.text += "3";
    }
    public void input4()
    {
        padInput.text += "4";
    }
    public void input5()
    {
        padInput.text += "5";
    }
    public void input6()
    {
        padInput.text += "6";
    }
    public void input7()
    {
        padInput.text += "7";
    }
    public void input8()
    {
        padInput.text += "8";
    }
    public void input9()
    {
        padInput.text += "9";
    }
    public void input0()
    {
        padInput.text += "0";
    }
    public void inputClear()
    {
        padInput.text = "";
    }
    public void inputEnter()
    {
        if (padInput.text == "0336")
        {
            door.canOpen = true;
        }
    }
}
