using System;
using DG.Tweening;
using UnityEngine;

public class UnitView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Sprite[] _animalIcons;

    [Header("Scale Pulse Settings")]
    private float _pulseScale = 1.25f;
    private float _pulseDuration = 0.15f; 
    private Ease _pulseEase = Ease.OutQuad;

    private Tween _currentScaleTween;
    private Vector3 _originalScale;

    private void Start()
    {
        _originalScale = transform.localScale;
    }

    public void AnimateScalePulse(Action onComplete = null)
    {
        // Якщо вже є анімація — завершуємо її
        _currentScaleTween?.Kill();
        
        Vector3 targetScale = _originalScale * _pulseScale;

        // Створюємо Sequence для чіткого контролю
        _currentScaleTween = DOTween.Sequence()
            .Append(transform.DOScale(targetScale, _pulseDuration).SetEase(_pulseEase))
            .Append(transform.DOScale(_originalScale, _pulseDuration).SetEase(Ease.InQuad))
            .OnComplete(() =>
            {
                _currentScaleTween = null;
                onComplete?.Invoke();
            });
    }

    public void DisplaySprite(int index)
    {
        if (index < 1 || index > _animalIcons.Length)
        {
            Debug.LogWarning($"Invalid sprite index: {index}");
            return;
        }

        _spriteRenderer.sprite = _animalIcons[index - 1];
    }

    // Опціонально: метод для примусового очищення твінів при знищенні об'єкта
    private void OnDestroy()
    {
        _currentScaleTween?.Kill();
    }
}