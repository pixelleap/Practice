using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 发光体控制器 - 控制可点击的发光元素
/// </summary>
public class LightElementController : BaseMovement
{
    private void Start()
    {
        Collider2D collider = GetComponent<Collider2D>();
        collider.isTrigger = true; 
        moveSpeed = DataManager.instance.currentData.moveSpeed * 1.2f; // 发光体移动稍快
    }
    
 
    
    // 移动和边界检查逻辑已在BaseMovement中实现
   
    /// <summary>
    /// 检测鼠标点击
    /// </summary>
    private void Update()
    {
        // 检测鼠标左键点击
        if (Input.GetMouseButtonDown(0) && !DataManager.instance.currentData.isGameOver)
        {
            // 检查发光体是否在探测区域内
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 0.5f);
            foreach (Collider2D collider in colliders)
            {
                if (collider.CompareTag("SurveyedArea"))
                {
                    Debug.Log("在探测区域内点击发光体，开始捕获");
                    Capture();
                    break;
                }
            }
        }
    }
    

    /// <summary>
    /// 捕获发光体
    /// </summary>
    private void Capture()
    {
        Debug.Log("成功捕获发光体！");
        DataManager.instance.LightElementCaptured();
        
        Destroy(gameObject);
    }
}