using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 目标控制器 - 控制可捕获的目标物体
/// </summary>
public class TargetController : BaseMovement
{
    public int targetNumber;       // 目标数字
    public bool isCapturing = false; // 是否正在被捕获
    private float baseSize;        // 基础大小
    public float currentSize;     // 当前大小
    public Camera worldCamera;
    
    private void Start()
    {        
        worldCamera = Camera.main;
        // Canvas canvas = GetComponentInChildren<Canvas>();
        // canvas.renderMode = RenderMode.WorldSpace;
        // canvas.worldCamera = worldCamera;
        baseSize = transform.localScale.x;
        currentSize = baseSize;
        moveSpeed = DataManager.instance.currentData.moveSpeed;
    }
    
    private void Update()
    {
        // 根据物体大小调整移动速度（越小越快）
        moveSpeed = DataManager.instance.currentData.moveSpeed * (baseSize / currentSize);
        
        // 如果正在被捕获，缩小目标
        if (isCapturing)
        {
            Shrink();
        }
    }
    
    
    /// <summary>
    /// 缩小物体
    /// </summary>
    private void Shrink()
    {
        currentSize -= DataManager.instance.currentData.smallerSpeed * Time.deltaTime;
        transform.localScale = new Vector3(currentSize, currentSize, 1);
        
        // 当物体缩小到最小尺寸时，完成捕获
        if (currentSize <= DataManager.instance.currentData.minScale)
        {
            Debug.Log($"目标 {targetNumber} 捕获完成！");
            // 目标被完全捕获
            DataManager.instance.TargetCaptured(targetNumber);


            Destroy(gameObject);
        }
    }
    
    
    /// <summary>
    /// 当探测区域进入目标触发器
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 只有当前需要捕获的目标才响应
        if (other.CompareTag("SurveyedArea") && targetNumber == DataManager.instance.currentData.currentTargetNumber && !DataManager.instance.currentData.isGameOver)
        {
            isCapturing = true;
            Debug.Log($"探测区域进入目标 {targetNumber}，开始捕获");
        }
    }

    /// <summary>
    /// 当探测区域离开发目标触发器
    /// </summary>
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("SurveyedArea"))
        {
            isCapturing = false;
            Debug.Log($"探测区域离开发目标 {targetNumber}，停止捕获");
        }
    }

}