using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] List<GameObject> levels;
    GameObject currentLevel;
    public int currentLevelNum = 2;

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
        Debug.Log("1" + currentLevelNum.ToString());
        if (PlayerPrefs.HasKey("level"))
        {
            currentLevelNum = PlayerPrefs.GetInt("level");
            Debug.Log("2");
        }

        if (currentLevel != null)
        {
            Destroy(currentLevel);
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
            currentLevelNum = 0;
            PlayerPrefs.DeleteAll();
            MenuManager.instance.Victory();
        }
    }

    public void Restart()
    {
        currentLevelNum = 0;
        PlayerPrefs.DeleteAll();
        LoadLevel();
    }
}
