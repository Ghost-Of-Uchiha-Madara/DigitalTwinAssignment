using UnityEngine;
using UnityEngine.Playables;

namespace DigitalTwin
{
    /// <summary>
    /// Controls the Roof-Lift Timeline animation (forward to open/lift roof,
    /// smoothly reversed back to closed when returning to Home/Overview).
    /// Falls back to a smooth transform lift if no PlayableAsset is assigned.
    /// </summary>
    public class RoofTimelineController : MonoBehaviour
    {
        [Header("Timeline")]
        [SerializeField] private PlayableDirector playableDirector;
        [SerializeField] private float playbackSpeed = 1.25f;

        [Header("Fallback Transform Lift (if no Timeline asset)")]
        [SerializeField] private Transform roofTransform;
        [SerializeField] private Vector3 closedLocalPosition;
        [SerializeField] private Vector3 openLocalOffset = new Vector3(0f, 12f, 0f);

        private Quaternion _closedLocalRotation;
        private Renderer[] _roofRenderers;

        public bool IsRoofOpen { get; private set; }

        private float _targetNormalizedTime;
        private float _currentNormalizedTime;
        private bool _hasCapturedClosedPos;

        private void Awake()
        {
            if (playableDirector == null)
            {
                playableDirector = GetComponent<PlayableDirector>();
            }
            if (roofTransform == null) roofTransform = transform;
            if (roofTransform != null)
            {
                closedLocalPosition = roofTransform.localPosition;
                _closedLocalRotation = roofTransform.localRotation;
                _hasCapturedClosedPos = true;
                _roofRenderers = roofTransform.GetComponentsInChildren<Renderer>(true);
            }
        }

        public void Configure(PlayableDirector director, Transform roofTarget)
        {
            playableDirector = director;
            roofTransform = roofTarget;
            if (roofTransform == null) roofTransform = transform;
            if (roofTransform != null)
            {
                closedLocalPosition = roofTransform.localPosition;
                _closedLocalRotation = roofTransform.localRotation;
                _hasCapturedClosedPos = true;
                _roofRenderers = roofTransform.GetComponentsInChildren<Renderer>(true);
            }
        }

        public void SetRoofOpen(bool open, bool immediate = false)
        {
            IsRoofOpen = open;
            _targetNormalizedTime = open ? 1f : 0f;

            if (immediate)
            {
                _currentNormalizedTime = _targetNormalizedTime;
                ApplyState(_currentNormalizedTime);
            }
        }

        private void Update()
        {
            if (Mathf.Approximately(_currentNormalizedTime, _targetNormalizedTime))
            {
                return;
            }

            float duration = (playableDirector != null && playableDirector.playableAsset != null && playableDirector.duration > 0.01)
                ? (float)playableDirector.duration
                : 1.2f;

            float step = (playbackSpeed / duration) * Time.deltaTime;
            _currentNormalizedTime = Mathf.MoveTowards(_currentNormalizedTime, _targetNormalizedTime, step);
            ApplyState(_currentNormalizedTime);
        }

        private void ApplyState(float normalizedTime)
        {
            bool visible = normalizedTime < 0.99f;
            if (_roofRenderers != null)
            {
                for (int i = 0; i < _roofRenderers.Length; i++)
                {
                    if (_roofRenderers[i] != null) _roofRenderers[i].enabled = visible;
                }
            }

            if (playableDirector != null && playableDirector.playableAsset != null)
            {
                playableDirector.time = normalizedTime * playableDirector.duration;
                playableDirector.Evaluate();
            }

            if (roofTransform != null && _hasCapturedClosedPos)
            {
                float eased = Mathf.SmoothStep(0f, 1f, normalizedTime);
                roofTransform.localPosition = Vector3.Lerp(closedLocalPosition, closedLocalPosition + openLocalOffset, eased);
                roofTransform.localRotation = _closedLocalRotation;
            }
        }
    }
}
