using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{

    private int chances = 7;

    // Start is called before the first frame update
    void Start()
    {
        if(!PlayerPrefs.HasKey("chancesKey")) {
            PlayerPrefs.SetInt("chancesKey", chances);
            PlayerPrefs.Save();
        }
        else {
            PlayerPrefs.DeleteKey("chancesKey");
            PlayerPrefs.SetInt("chancesKey", chances);
            PlayerPrefs.Save();
        }
    }

    public void SetChances() {
        int c = PlayerPrefs.GetInt("chancesKey");
        PlayerPrefs.SetInt("chancesKey", c - 1);
        PlayerPrefs.Save();
    }

    public int GetChances() {
        return PlayerPrefs.GetInt("chancesKey");
    }

}