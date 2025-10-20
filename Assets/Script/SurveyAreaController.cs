using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 探测区域控制器 - 控制随鼠标移动的可见区域
/// </summary>
public class SurveyAreaController : MonoBehaviour
{
    public Camera mainCamera;
    

    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        
        // 设置标签以便其他物体识别
        gameObject.tag = "SurveyedArea";
    }

    private void Update()
    {
        // 获取鼠标屏幕坐标
        Vector3 mouseScreenPos = Input.mousePosition;

        // 校验鼠标坐标是否合法（排除无穷大/非数值）
        if (float.IsInfinity(mouseScreenPos.x) || float.IsInfinity(mouseScreenPos.y)
            || float.IsNaN(mouseScreenPos.x) || float.IsNaN(mouseScreenPos.y))
        {
            Debug.LogWarning("检测到无效鼠标坐标", this);
            return;
        }

        // 限制鼠标坐标在屏幕范围内
        mouseScreenPos.x = Mathf.Clamp(mouseScreenPos.x, 0, Screen.width);
        mouseScreenPos.y = Mathf.Clamp(mouseScreenPos.y, 0, Screen.height);

        // 转换屏幕坐标到世界坐标
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, 10));

        // 更新物体位置（固定z=0，适配2D场景）
        transform.position = new Vector3(mouseWorldPos.x, mouseWorldPos.y, 0);
    }

}
