using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 黑屏遮罩控制器 - 实现鼠标周围的动态透视效果
/// </summary>
public class BlackMaskController : MonoBehaviour
{
    public Material maskMaterial;    
    public Camera mainCamera;
    public float viewRadius = 50f;  // 可视半径
    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        // 确保材质存在
        if (maskMaterial != null)
        {
            // 初始化shader参数
            maskMaterial.SetFloat("_Radius", viewRadius);
        }
    }

    private void Update()
    {
        // 更新鼠标位置到shader
        if (maskMaterial != null)
        {            
            maskMaterial.SetVector("_Vector2", new Vector4(Input.mousePosition.x - Screen.width/2, Input.mousePosition.y - Screen.height/2, 0,0));
        }
    }
}
