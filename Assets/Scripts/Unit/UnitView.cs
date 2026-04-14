using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Sprite[] _animalIcons;

    public void DisplaySprite(int index)
    {
        _spriteRenderer.sprite = _animalIcons[index-1];
    }
}
