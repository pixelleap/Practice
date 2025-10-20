using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// 数据类更新为区分目标和发光体
[System.Serializable]
public class GameData
{
    public int totalTargets;          // 目标总数
    public int remainingTargets;      // 剩余目标数
    public int currentTargetNumber;   // 当前需要寻找的目标数字
    public int lightElementsTotal;    // 发光体总数
    public int lightElementsCurrent;  // 当前发光体数量
    public int lightElementsActive;   // 活跃的发光体数量
    public float minScale;            // 目标缩放到最小的尺寸
    public float moveSpeed;           // 基础移动速度
    public float smallerSpeed;        // 缩小速度
    public float lightElementTimeBonus; // 捕获发光体增加的时间
    public int time;                  // 剩余时间
    public bool isGameOver;           // 游戏是否结束
}


/// <summary>
/// 集中管理游戏数据
/// </summary>
public class DataManager : MonoBehaviour
{
    public static DataManager instance;
    public GameData currentData;
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        // 初始化数据
        InitializeGameData();
    }
    
    /// <summary>
    /// 初始化游戏数据
    /// </summary>
    public void InitializeGameData()
    {
        currentData = new GameData();
        currentData.totalTargets = 6;          // 目标数字1-6
        currentData.remainingTargets = 6;
        currentData.currentTargetNumber = 1;   // 从1开始
        currentData.lightElementsTotal = 10;   // 发光体总数
        currentData.lightElementsCurrent = 0;
        currentData.lightElementsActive = 0;
        currentData.minScale = 0.35f;
        currentData.moveSpeed = 2f;
        currentData.smallerSpeed = 0.3f;
        currentData.lightElementTimeBonus = 3f; // 捕获发光体增加3秒
        currentData.time = 30;                 // 初始时间60秒
        currentData.isGameOver = false;
    }





    /// <summary>
    /// 目标被捕获
    /// </summary>
    public void TargetCaptured(int targetNumber)
    {
        if (targetNumber == currentData.currentTargetNumber)
        {
            currentData.remainingTargets--;
            currentData.currentTargetNumber++;
            
            // 检查是否所有目标都已捕获
            if (currentData.remainingTargets <= 0)
            {
                currentData.isGameOver = true;
                
            }
        }
    }
    
    /// <summary>
    /// 发光体被捕获
    /// </summary>
    public void LightElementCaptured()
    {
        currentData.lightElementsActive--;
        currentData.time += (int)currentData.lightElementTimeBonus;
    }
    
    /// <summary>
    /// 游戏结束
    /// </summary>
    public void GameOver(bool isWin)
    {
        currentData.isGameOver = true;
    }
}
