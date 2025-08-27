using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{

    void Start() {
        PlayerPrefs.SetInt("scoreKey", 0);        
    }

    public void ShowMenu() {
        SceneManager.LoadScene("Menu");
    }

    public void StartGame() {
        SceneManager.LoadScene("Course_1");
    }

    public void ShowHowToPlay() {
        SceneManager.LoadScene("HowToPlay");
    }

    public void QuitGame() {
        Application.Quit();
    }

}