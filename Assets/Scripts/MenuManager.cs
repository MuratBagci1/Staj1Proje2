using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] GameObject winPopUp;
    [SerializeField] GameObject losePopUp;
    [SerializeField] GameObject victoryPopUp;
    [SerializeField] Button ttpButton;
    [SerializeField] TextMeshProUGUI levelText;

    public bool isPaused;
    public static Action<bool> OnPauseGame;
    public static Action OnReloadGame;
    public static Action<float> SendRotation;
    public static Action<float> SendOffset;

    public static MenuManager instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(instance);
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        LevelManager.instance.OnLoad += SetTexts;
    }

    private void Start()
    {
        FinishLine.OnFinishLine += WinPopUp;
        PauseGame(true);
    }

    private void SetTexts()
    {
        levelText.gameObject.SetActive(true);
        levelText.text = (LevelManager.instance.currentLevelNum + 1).ToString();
    }

    public void PauseGame(bool isPaused)
    {
        if (isPaused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
        OnPauseGame?.Invoke(isPaused);
    }
    private void WinPopUp()
    {
        winPopUp.SetActive(true);
        LevelManager.instance.SaveLevel();
        PauseGame(true);
    }

    public void LosePopUp()
    {
        PauseGame(true);
        losePopUp.SetActive(true);
    }

    public void ReTry()
    {
        PauseGame(false);
        LevelManager.instance.LoadLevel();
        losePopUp.SetActive(false);
    }

    public void Next()
    {
        LevelManager.instance.LoadLevel();
        PauseGame(false);
        winPopUp.SetActive(false);
    }

    public void Victory()
    {
        PauseGame(true);
        winPopUp.SetActive(false);
        victoryPopUp.SetActive(true);
    }

    public void Restart()
    {
        PauseGame(false);
        victoryPopUp.SetActive(false);
        LevelManager.instance.Restart();
    }

    public void StartGame()
    {
        SendRotation?.Invoke(0f);
        ttpButton.gameObject.SetActive(false);
        PauseGame(false);
    }
}
