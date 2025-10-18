using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadScene : MonoBehaviour
{
    public string sceneName;
    public Button Button;
    private void Start()
    {
        Button.onClick.AddListener(LoadSceneByButton);
    }

    public void LoadSceneByButton() 
    {
        SceneManager.LoadSceneAsync(sceneName);
    }
}
