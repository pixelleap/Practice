using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 基础移动组件 - 提供随机移动和边界检测功能
/// </summary>
public class BaseMovement : MonoBehaviour
{
    protected float moveSpeed = 2f;
    protected float lastDirectionChangeTime = 0;
    protected float directionChangeInterval = 1f;
    
    // 边界检查
    protected virtual void FixedUpdate()
    {
        // 每帧随机改变移动方向
        if (Time.time - lastDirectionChangeTime > directionChangeInterval)
        {
            ChangeDirection();
            lastDirectionChangeTime = Time.time;
        }
        
        // 检查边界
        CheckBounds();
    }
    
    /// <summary>
    /// 改变移动方向
    /// </summary>
    protected void ChangeDirection()
    {
        Rigidbody2D rb2d = GetComponent<Rigidbody2D>();
        if (rb2d != null)
        {
            float x = Random.Range(-1f, 1f);
            float y = Random.Range(-1f, 1f);
            rb2d.velocity = new Vector2(x, y).normalized * moveSpeed;
        }
    }
    
    /// <summary>
    /// 检查并限制在屏幕边界内
    /// </summary>
    protected void CheckBounds()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return;
        
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(transform.position);
        
        // 如果超出屏幕边界，调整位置
        if (viewportPos.x < 0.1f || viewportPos.x > 0.9f || viewportPos.y < 0.1f || viewportPos.y > 0.9f)
        {
            // 向屏幕中心移动
            Vector3 centerDirection = (mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0)) - transform.position).normalized;
            Rigidbody2D rb2d = GetComponent<Rigidbody2D>();
            if (rb2d != null)
            {
                rb2d.velocity = centerDirection * moveSpeed;
            }
        }
    }
}
