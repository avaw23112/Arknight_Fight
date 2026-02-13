using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Core.Interactive.UI
{
    public interface IUITransitionService
    {
        UniTask PlayShowAsync(UIViewBase view);
        UniTask PlayHideAsync(UIViewBase view);
    }

    /// <summary>
    /// 默认基于 DOTween 的进出场动画。
    /// </summary>
    public class UITransitionService : IUITransitionService
    {
        public float Duration = 0.15f;
        public Ease Ease = Ease.OutQuad;

        public async UniTask PlayShowAsync(UIViewBase view)
        {
            var canvasGroup = GetOrAddCanvasGroup(view);
            view.gameObject.SetActive(true);
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            if (Duration <= 0f)
            {
                canvasGroup.alpha = 1f;
            }
            else
            {
                await canvasGroup.DOFade(1f, Duration).SetEase(Ease).AsyncWaitForCompletion();
            }

            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        public async UniTask PlayHideAsync(UIViewBase view)
        {
            var canvasGroup = view.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                view.gameObject.SetActive(false);
                return;
            }

            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            if (Duration > 0f)
            {
                await canvasGroup.DOFade(0f, Duration).SetEase(Ease).AsyncWaitForCompletion();
            }

            view.gameObject.SetActive(false);
        }

        private static CanvasGroup GetOrAddCanvasGroup(UIViewBase view)
        {
            if (!view.TryGetComponent(out CanvasGroup canvasGroup))
            {
                canvasGroup = view.gameObject.AddComponent<CanvasGroup>();
            }

            return canvasGroup;
        }
    }
}
