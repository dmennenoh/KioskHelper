using DG.Tweening;
using UnityEngine;

/*
    Simple UI Animator
    Adds animatable Show() Hide() methods to any UI object
*/

namespace KioskHelper
{    
    //Needs CG for fading
    [RequireComponent(typeof(CanvasGroup))]

    public class SimpleUIAnimator : MonoBehaviour
    {
        //Events invoked when the animation is finished - runs off DoTween.OnComplete
        public event System.Action OnShowComplete;
        public event System.Action OnHideComplete;

        [Header("General Settings")]
        [SerializeField] private bool startHidden = true;
        [SerializeField] private bool showOnStart = true;
        [SerializeField] private float inDuration = 0.25f;
        [SerializeField] private float outDuration = 0.25f;

        [Header("Animation Options")]
        [SerializeField] private bool fadeIn = true;
        [SerializeField] private bool fadeOut = true;  
        [SerializeField] private bool scaleIn = true;
        [SerializeField] private bool scaleOut = true;  
        [SerializeField] private bool moveIn = false;
        [SerializeField] private bool moveOut = false;        

        [Header("Hidden State")]
        [SerializeField, Range(0f, 200f)]
        private float scaleX = 90f;
        [SerializeField, Range(0f, 200f)]
        private float scaleY = 90f;
        [SerializeField] private float offsetX = 0f;
        [SerializeField] private float offsetY = -50f;

        [Header("Animation Ease")]
        [SerializeField] private Ease easeIn = Ease.OutBack;
        [SerializeField] private Ease easeOut = Ease.InBack;
        
        //the currently active show or hide sequence
        private Sequence activeSequence;
        private CanvasGroup canvasGroup;
        private RectTransform rectTransform;
        private float originalAlpha;
        private Vector3 originalScale;
        private Vector2 originalPosition;



        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            rectTransform = GetComponent<RectTransform>();

            //cache these for going back to
            originalAlpha = canvasGroup.alpha;
            originalPosition = rectTransform.anchoredPosition;
            originalScale = rectTransform.localScale;

            if (startHidden)
                SetHiddenState();
        }

        private void Start()
        {
            if(showOnStart)
                Show();
        }

        private void SetHiddenState()
        {
             if (fadeIn)
                canvasGroup.alpha = 0f;

            if (scaleIn)
            {                
                rectTransform.localScale = new Vector3(
                    originalScale.x * (scaleX / 100f),
                    originalScale.y * (scaleY / 100f),
                    originalScale.z
                );
            }

            if (moveIn)
            {
                rectTransform.anchoredPosition = originalPosition + new Vector2(offsetX, offsetY);
            }
        }

        //Shows the UI object according to the set animation parameters
        public void Show()
        {
            activeSequence?.Kill();
            activeSequence = BuildShowSequence();
            activeSequence.OnComplete(() => {OnShowComplete?.Invoke();});
            activeSequence.Play();
        }

        //Hides the UI object according to the set animation parameters
        public void Hide(bool withAnimation = true)
        {
            activeSequence?.Kill();

            if(withAnimation)
            {                
                activeSequence = BuildHideSequence();
                activeSequence.OnComplete(() => {OnHideComplete?.Invoke();});
                activeSequence.Play();
            }
            else
            {
                SetHiddenState();
                OnHideComplete?.Invoke();
            }            
        }

        //Returns a DOTWeen sequence that is the Show() animation
        //sequence.Join() plays animations simultaneously with the previous tween
        //instead of sequentially like Append() would do.
        private Sequence BuildShowSequence()
        {
            Sequence sequence = DOTween.Sequence();

            if (fadeIn)
                sequence.Join(canvasGroup.DOFade(originalAlpha, inDuration));

            if (scaleIn)
                sequence.Join(rectTransform.DOScale(originalScale, inDuration).SetEase(easeIn));

            if (moveIn)
                sequence.Join(rectTransform.DOAnchorPos(originalPosition, inDuration).SetEase(easeIn));

            return sequence;
        }

        private Sequence BuildHideSequence()
        {
            Sequence sequence = DOTween.Sequence();

            if (fadeOut)
                sequence.Join(canvasGroup.DOFade(0, inDuration));

            if (scaleOut)
            {
                Vector3 v = new Vector3(
                    originalScale.x * (scaleX / 100f),
                    originalScale.y * (scaleY / 100f),
                    originalScale.z);
                sequence.Join(rectTransform.DOScale(v, inDuration).SetEase(easeOut));
            }

            if (moveOut)
            {
                Vector2 v = originalPosition + new Vector2(offsetX, offsetY);
                sequence.Join(rectTransform.DOAnchorPos(v, inDuration).SetEase(easeOut));
            }

            return sequence;
        }

    }//class
}//namespace


