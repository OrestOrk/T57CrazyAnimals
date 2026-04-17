using UnityEngine;
using UnityEngine.UI;
using System;
public class SettingsView : BaseWindow
{
    [Header("Settings Logic")]
    [SerializeField] private SettingsController controller;
    
    [Header("Control Buttons")]
    [SerializeField] private Button openButton;  
    [SerializeField] private Button closeButton; 

    [Header("Toggle Buttons")]
    [SerializeField] private Button soundToggleBtn;
    [SerializeField] private Button musicToggleBtn;

    [Header("Sprites (0 - On, 1 - Off)")]
    [SerializeField] private Sprite[] musicSprites;
    [SerializeField] private Sprite[] soundSprites;

    protected override void Awake()
    {
        base.Awake(); // Виклик ініціалізації з BaseWindow

        openButton.onClick.AddListener(Open);
        closeButton.onClick.AddListener(Close);

        soundToggleBtn.onClick.AddListener(() => { controller.ToggleSound(); UpdateToggles(); });
        musicToggleBtn.onClick.AddListener(() => { controller.ToggleMusic(); UpdateToggles(); });
    }

    public  void Open()
    {
        UpdateToggles();
        base.Open(); 
        //Тут можна додати відтворення звуку відкриття вікна
        AudioController.Instance.PlayButtonSound();
    }

    public  void Close()
    {
        base.Close();
        // Тут можна додати звук закриття
        AudioController.Instance.PlayButtonSound();
    }

    private void UpdateToggles()
    {
        soundToggleBtn.image.sprite = controller.IsSoundEnabled ? soundSprites[0] : soundSprites[1];
        musicToggleBtn.image.sprite = controller.IsMusicEnabled ? musicSprites[0] : musicSprites[1];
    }
}