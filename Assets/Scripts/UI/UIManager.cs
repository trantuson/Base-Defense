using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private int gold = 200;
    [SerializeField] private int currenGold = 0;
    [SerializeField] private TMP_Text goldText;

    private void Start()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        currenGold = gold;
        goldText.text = currenGold.ToString();
    }
    public void AddGold(int amount)
    {
        currenGold += amount;
        goldText.text = currenGold.ToString();
    }
    public bool RemoveGold(int amount)
    {
        if(currenGold >= amount)
        {
            currenGold -= amount;
            goldText.text = currenGold.ToString();
            return true;
        }
        goldText.text = currenGold.ToString();
        return false;
    }
    public void ButtonRePlay()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        GameOver.isGameOver = false;
    }
}
