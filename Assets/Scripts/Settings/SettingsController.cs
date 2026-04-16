using UnityEngine;
using System;

public class SettingsController : MonoBehaviour
{
    public static event Action<bool> OnSoundToggled;
    public static event Action<bool> OnMusicToggled;

    private const string SoundKey = "Settings_SoundEnabled";
    private const string MusicKey = "Settings_MusicEnabled";

    public bool IsSoundEnabled { get; private set; }
    public bool IsMusicEnabled { get; private set; }

    private void Awake()
    {
        IsSoundEnabled = PlayerPrefs.GetInt(SoundKey, 1) == 1;
        IsMusicEnabled = PlayerPrefs.GetInt(MusicKey, 1) == 1;
        
        // Початкове сповіщення (виконується після Awake всіх скриптів)
        Invoke(nameof(NotifyInitialState), 0.1f);
    }

    private void NotifyInitialState()
    {
        OnSoundToggled?.Invoke(IsSoundEnabled);
        OnMusicToggled?.Invoke(IsMusicEnabled);
    }

    public void ToggleSound()
    {
        IsSoundEnabled = !IsSoundEnabled;
        PlayerPrefs.SetInt(SoundKey, IsSoundEnabled ? 1 : 0);
        PlayerPrefs.Save();
        OnSoundToggled?.Invoke(IsSoundEnabled);
        //Audio
    }

    public void ToggleMusic()
    {
        IsMusicEnabled = !IsMusicEnabled;
        PlayerPrefs.SetInt(MusicKey, IsMusicEnabled ? 1 : 0);
        PlayerPrefs.Save();
        OnMusicToggled?.Invoke(IsMusicEnabled);
        //audio
    }
}