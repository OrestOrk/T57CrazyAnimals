using UnityEngine;
using DG.Tweening;
using System;

[RequireComponent(typeof(CanvasGroup))]
public abstract class BaseWindow : MonoBehaviour
{
    [Header("Base Window Settings")]
    [SerializeField] protected GameObject windowRoot;
    [SerializeField] protected RectTransform contentTransform;
    [SerializeField] protected float animDuration = 0.3f;

    protected CanvasGroup canvasGroup;

    protected virtual void Awake()
    {
        canvasGroup = windowRoot.GetComponent<CanvasGroup>();
        
        // Початковий стан
        windowRoot.SetActive(false);
        canvasGroup.alpha = 0;
        contentTransform.localScale = Vector3.zero;
    }

    public void Open(Action action = null)
    {
        windowRoot.SetActive(true);
        
        canvasGroup.DOKill(); // Зупиняємо попередні анімації, якщо вони були
        contentTransform.DOKill();

        canvasGroup.DOFade(1f, animDuration).SetUpdate(true);
        contentTransform.DOScale(1f, animDuration)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .OnComplete(OnOpenComplete);
        action?.Invoke();
    }

    public  void Close(Action action = null)
    {
        canvasGroup.DOKill();
        contentTransform.DOKill();

        canvasGroup.DOFade(0f, animDuration).SetUpdate(true);
        contentTransform.DOScale(0f, animDuration)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                windowRoot.SetActive(false);
                OnCloseComplete();
                action?.Invoke();
            });
    }

    // Методи для додаткової логіки в спадкоємцях
    protected virtual void OnOpenComplete() { }
    protected virtual void OnCloseComplete() { }
}