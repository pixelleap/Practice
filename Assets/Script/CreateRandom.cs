using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 随机生成目标和发光体的脚本
/// </summary>
public class CreateRandom : MonoBehaviour
{
    public GameObject targetPrefab;       // 目标预制件
    public GameObject lightElementPrefab; // 发光体预制件
    public Camera mainCamera;
    public float spawnInterval = 0.5f;    // 生成间隔
    public float lightElementSpawnInterval = 5f; // 发光体补充间隔
    
    private List<int> activeTargets = new List<int>(); // 当前场景中活跃的目标
    private float lastLightElementSpawnTime; // 上次生成发光体的时间

    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        lastLightElementSpawnTime = Time.time;
        
        // 初始生成所有目标（数字1-6）
        SpawnAllTargets();
    }

    private void Update()
    {
        // 定期补充发光体
        if (Time.time - lastLightElementSpawnTime > lightElementSpawnInterval &&
            DataManager.instance.currentData.lightElementsActive < DataManager.instance.currentData.lightElementsTotal)
        {
            SpawnLightElement();
            lastLightElementSpawnTime = Time.time;
        }
    }

    /// <summary>
    /// 生成所有目标（数字1-6）
    /// </summary>
    private void SpawnAllTargets()
    {
        for (int i = 1; i <= 6; i++)
        {
            SpawnTarget(i);
            activeTargets.Add(i);
        }
    }

    /// <summary>
    /// 生成指定数字的目标
    /// </summary>
    private void SpawnTarget(int targetNumber)
    {
        Vector3 spawnPosition = GetRandomSpawnPosition();
        GameObject target = Instantiate(targetPrefab, spawnPosition, Quaternion.identity);
        
        // 设置目标数字
        TextMeshPro numberText = target.GetComponentInChildren<TextMeshPro>();
        if (numberText != null)
        {
            numberText.text = targetNumber.ToString();
        }
        // 设置目标组件
        TargetController targetController = target.AddComponent<TargetController>();
        targetController.targetNumber = targetNumber;
    }

    /// <summary>
    /// 生成发光体
    /// </summary>
    private void SpawnLightElement()
    {
        Vector3 spawnPosition = GetRandomSpawnPosition();
        Instantiate(lightElementPrefab, spawnPosition, Quaternion.identity);

        DataManager.instance.currentData.lightElementsActive++;
    }

    /// <summary>
    /// 获取随机生成位置
    /// </summary>
    private Vector3 GetRandomSpawnPosition()
    {
        // 获取屏幕边界
        float minX = 100;
        float minY = 100;
        float maxX = Screen.width - 100;
        float maxY = Screen.height - 100;
        
        // 随机位置
        Vector3 instantiateV3 = new Vector3(Random.Range(minX, maxX), Random.Range(minY, maxY), mainCamera.nearClipPlane);
        return mainCamera.ScreenToWorldPoint(instantiateV3);
    }

    /// <summary>
    /// 目标被移除时调用
    /// </summary>
    public void RemoveTarget(int targetNumber)
    {
        activeTargets.Remove(targetNumber);
    }
}
