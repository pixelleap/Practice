using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Text timerText;       // 显示剩余时间
    public Text targetText;      // 显示当前需要寻找的目标数字
    public Text remainingText;   // 显示剩余目标数量
    public Text noticeText;      // 显示游戏结果
    public Button restartButton; // 重新开始按钮
    
    private void Start()
    {
        Time.timeScale = 1;
        noticeText.text = "";
        StartCoroutine(UpdateTimer());
        restartButton.onClick.AddListener(RestartGame);
    }

    private void Update()
    {
        UpdateUI();

        //加一个胜利检测
        if (DataManager.instance.currentData.remainingTargets <= 0)
        {
            GameOver(true);
        }
    }

    /// <summary>
    /// 更新UI显示
    /// </summary>
    private void UpdateUI()
    {
        if (DataManager.instance.currentData != null)
        {
            targetText.text = $"当前目标: {DataManager.instance.currentData.currentTargetNumber}";
            remainingText.text = $"剩余目标: {DataManager.instance.currentData.remainingTargets}";
            timerText.text = $"剩余时间: {DataManager.instance.currentData.time}s";
        }
    }

    /// <summary>
    /// 重新开始游戏
    /// </summary>
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        DataManager.instance.InitializeGameData();
        Time.timeScale = 1;
    }

    /// <summary>
    /// 更新计时器
    /// </summary>
    private IEnumerator UpdateTimer()
    {
        while (!DataManager.instance.currentData.isGameOver && DataManager.instance.currentData.time > 0)
        {
            yield return new WaitForSeconds(1f);
            DataManager.instance.currentData.time--;
            timerText.text = $"剩余时间: {DataManager.instance.currentData.time}s";
        }

        // 检查游戏结果
        if (DataManager.instance.currentData.time <= 0)
        {
            GameOver(false);
        }

       
    }

    /// <summary>
    /// 游戏结束
    /// </summary>
    public void GameOver(bool isWin)
    {
        DataManager.instance.GameOver(isWin);
        noticeText.text = isWin ? "恭喜获胜！" : "时间到！游戏结束！";
        Time.timeScale = 0;
    }
}
