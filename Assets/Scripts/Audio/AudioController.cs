using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioController : MonoBehaviour
{
    public static AudioController Instance;
    private AudioView _view;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        _view = GetComponent<AudioView>();
        
        SettingsController.OnMusicToggled += ControllMusic;
        SettingsController.OnSoundToggled += ControllSound;
    }

    public void PlayButtonSound()
    {
        PlayClip(_view.buttonClip);
    }

    public void PlaySelectedUnitClip()
    {
        PlayClip(_view.selectUnitClip);
    }

    public void PlayMovementClip()
    {
        PlayClip(_view.movementClip);
    }

    public void PlayGameOverClip()
    {
        PlayClip(_view.gameOverClip);
    }

    public void PlayAttackClip()
    {
        PlayClip(_view.attackClip);
    }
    
    private void PlayClip(AudioClip clip)
    {
        _view.soundSource.PlayOneShot(clip);
    }
    
    private void ControllMusic(bool state)
    {
        if (state)
        {
            _view.musicSource.volume = 0.5f;
        }
        else
        {
            _view.musicSource.volume = 0f;
        }
    }

    public void ControllSound(bool state)
    {
        if (state)
        {
            _view.soundSource.volume = 0.5f;
        }
        else
        {
            _view.soundSource.volume = 0f;
        }
    }

    private void OnDestroy()
    {
        SettingsController.OnMusicToggled -= ControllMusic;
        SettingsController.OnSoundToggled -= ControllSound;
    }
}
