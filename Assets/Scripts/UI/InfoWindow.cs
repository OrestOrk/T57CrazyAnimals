using UnityEngine;
using UnityEngine.UI;

public class InfoWindow : BaseWindow
{
    [SerializeField] private Button _openButton;
    [SerializeField] private Button _closeButton;

    [SerializeField] private Button _previous;
    [SerializeField] private Button _next;

    [SerializeField] private GameObject[] _content;
    
    private int _contentIndex = 0;

    private void Start()
    {
        _openButton.onClick.AddListener(HandleOpen);
        _closeButton.onClick.AddListener(HandleClose);
            
        _previous.onClick.AddListener(Previous);
        _next.onClick.AddListener(Next);
    }

    private void HandleOpen()
    {
        CloseAll();
        
        _content[_contentIndex].SetActive(true);
        
        Open();
        
        AudioController.Instance.PlayButtonSound();
    }
    
    private void HandleClose()
    {
        Close();
        //Close
        AudioController.Instance.PlayButtonSound();
    }
    
    private void Previous()
    {
        _contentIndex--;
        if (_contentIndex < 0)
        {
            _contentIndex = _content.Length - 1;
        }

        for (int i = 0; i < _content.Length; i++)
        {
            _content[i].SetActive(i == _contentIndex);
        }
        //audio
        AudioController.Instance.PlayButtonSound();
    }

    private void Next()
    {
        _contentIndex++;

        if (_contentIndex >= _content.Length)
        {
            _contentIndex = 0;
        }

        for (int i = 0; i < _content.Length; i++)
        {
            _content[i].SetActive(i == _contentIndex);
        }
        
        AudioController.Instance.PlayButtonSound();
    }

    private void CloseAll()
    {
        foreach (var window in _content)
        {
            window.SetActive(false);
        }
    }
    
}
