using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioView : MonoBehaviour
{
    [SerializeField] public AudioSource musicSource;
    [SerializeField] public AudioSource soundSource;
    
    public AudioClip buttonClip;
    public AudioClip selectUnitClip;
    public AudioClip movementClip;
    public AudioClip gameOverClip;
    public AudioClip attackClip;
}
