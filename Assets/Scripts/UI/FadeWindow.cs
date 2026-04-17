using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeWindow : MonoBehaviour
{
    [SerializeField] private GameObject _window;

    public void ShowFade()
    {
        _window.SetActive(true);
        Debug.Log("Show Fade");
        
        Invoke(nameof(Close),2f);
    }

    private void Close()
    {
        _window.SetActive(false);
    }
}
