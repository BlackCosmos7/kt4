using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class nextScene : MonoBehaviour
{
    public void loadsceneGame()
    {
        SceneManager.LoadScene(3);
    }

    public void loadsceneTutorial()
    {
        SceneManager.LoadScene(2);
    }

    public void loadsceneLvl2()
    {
        SceneManager.LoadScene(4); 
    }
}
