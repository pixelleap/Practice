using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 探测区域控制器 - 控制随鼠标移动的可见区域
/// </summary>
public class SurveyAreaController : MonoBehaviour
{
    public Camera mainCamera;
    
    private CircleCollider2D circleCollider;

    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        circleCollider = GetComponent<CircleCollider2D>();
        
        // 设置标签以便其他物体识别
        gameObject.tag = "SurveyedArea";
    }

    private void Update()
    {
        // 跟随鼠标移动
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10));
        transform.position = new Vector3(mouseWorldPos.x, mouseWorldPos.y, 0);
    }


    public IEnumerator MouseMove()
    {
        while (true)
        {
            // 跟随鼠标移动
            Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10));
            transform.position = new Vector3(mouseWorldPos.x, mouseWorldPos.y, 0);
            yield return new WaitForSeconds(3f);
        }
    }
}
