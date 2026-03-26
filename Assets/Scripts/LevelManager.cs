using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] List<GameObject> levels;
    GameObject currentLevel;
    public int currentLevelNum = 0;

    public Action OnLoad;

    public static LevelManager instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(instance);
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        LoadLevel();
    }

    public void LoadLevel()
    {
        if (PlayerPrefs.HasKey("level"))
        {
            currentLevelNum = PlayerPrefs.GetInt("level");
            if(currentLevel != null)
            {
                Destroy(currentLevel);
            }
        }
        currentLevel = Instantiate(levels[currentLevelNum]);
        OnLoad?.Invoke();
    }

    public void SaveLevel()
    {
        currentLevelNum++;
        if(currentLevelNum < 3)
        {
            PlayerPrefs.SetInt("level", currentLevelNum);
        }
        else
        {
            MenuManager.instance.Victory();
        }
    }

    public void Restart()
    {

    }
}
