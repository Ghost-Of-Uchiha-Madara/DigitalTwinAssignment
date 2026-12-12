using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace DigitalTwin
{
    /// <summary>
    /// Smoothly transitions the main camera between Home/Overview, Interior,
    /// Zone focus, and CCTV viewpoints, while allowing interactive orbit/zoom.
    /// </summary>
    public class DigitalTwinCameraController : MonoBehaviour
    {
        [Header("Home & Interior Presets")]
        [SerializeField] private Vector3 homePivot = Vector3.zero;
        [SerializeField] private float homeDistance = 48f;
        [SerializeField] private float homePitch = 34f;
        [SerializeField] private float homeYaw = -40f;

        [SerializeField] private Vector3 interiorPivot = new Vector3(-4f, 1f, 0f);
        [SerializeField] private float interiorDistance = 36f;
        [SerializeField] private float interiorPitch = 48f;
        [SerializeField] private float interiorYaw = -25f;

        [Header("Transition & Orbit Settings")]
        [SerializeField] private float transitionSpeed = 5f;
        [SerializeField] private float orbitSensitivity = 0.25f;
        [SerializeField] private float zoomSensitivity = 2.5f;
        [SerializeField] private float minDistance = 5f;
        [SerializeField] private float maxDistance = 85f;
        [SerializeField] private float minPitch = 8f;
        [SerializeField] private float maxPitch = 82f;

        private Vector3 _targetPivot;
        private float _targetDistance;
        private float _targetPitch;
        private float _targetYaw;

        private Vector3 _currentPivot;
        private float _currentDistance;
        private float _currentPitch;
        private float _currentYaw;

        private bool _isCctvLocked;
        private Vector3 _cctvPosition;
        private Quaternion _cctvRotation;

        private void Awake()
        {
            _targetPivot = homePivot;
            _targetDistance = homeDistance;
            _targetPitch = homePitch;
            _targetYaw = homeYaw;

            _currentPivot = _targetPivot;
            _currentDistance = _targetDistance;
            _currentPitch = _targetPitch;
            _currentYaw = _targetYaw;
        }

        public void ConfigurePresets(Vector3 homePiv, float homeDist, Vector3 interiorPiv, float interiorDist)
        {
            homePivot = homePiv;
            homeDistance = homeDist;
            interiorPivot = interiorPiv;
            interiorDistance = interiorDist;
        }

        public void MoveToHomeView(bool immediate = false)
        {
            _isCctvLocked = false;
            _targetPivot = homePivot;
            _targetDistance = homeDistance;
            _targetPitch = homePitch;
            _targetYaw = homeYaw;

            if (immediate)
            {
                SnapToTarget();
            }
        }

        public void MoveToInteriorOverview()
        {
            _isCctvLocked = false;
            _targetPivot = interiorPivot;
            _targetDistance = interiorDistance;
            _targetPitch = interiorPitch;
            _targetYaw = interiorYaw;
        }

        public void FocusOnZone(ZoneTelemetryData zone)
        {
            if (zone == null) return;
            _isCctvLocked = false;
            _targetPivot = zone.focusTarget != null ? zone.focusTarget.position : interiorPivot;
            _targetDistance = Mathf.Clamp(zone.cameraDistance, minDistance, maxDistance);
            _targetPitch = Mathf.Clamp(zone.cameraPitch, minPitch, maxPitch);
            _targetYaw = zone.cameraYaw;
        }

        public void MoveToCctvAngle(ZoneCameraAngle cctv)
        {
            if (cctv == null) return;
            _isCctvLocked = true;
            _cctvPosition = cctv.transform.position;
            _cctvRotation = cctv.GetWorldRotation();
        }

        private void LateUpdate()
        {
            HandleUserOrbitAndZoom();

            if (_isCctvLocked)
            {
                float t = 1f - Mathf.Exp(-transitionSpeed * Time.deltaTime);
                transform.position = Vector3.Lerp(transform.position, _cctvPosition, t);
                transform.rotation = Quaternion.Slerp(transform.rotation, _cctvRotation, t);
                return;
            }

            float lerpFactor = 1f - Mathf.Exp(-transitionSpeed * Time.deltaTime);
            _currentPivot = Vector3.Lerp(_currentPivot, _targetPivot, lerpFactor);
            _currentDistance = Mathf.Lerp(_currentDistance, _targetDistance, lerpFactor);
            _currentPitch = Mathf.Lerp(_currentPitch, _targetPitch, lerpFactor);
            _currentYaw = Mathf.LerpAngle(_currentYaw, _targetYaw, lerpFactor);

            ApplyOrbitTransform();
        }

        private void HandleUserOrbitAndZoom()
        {
            if (_isCctvLocked) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

#if ENABLE_INPUT_SYSTEM
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            if (mouse.rightButton.isPressed || mouse.middleButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                _targetYaw += delta.x * orbitSensitivity;
                _targetPitch = Mathf.Clamp(_targetPitch - delta.y * orbitSensitivity, minPitch, maxPitch);
            }

            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                _targetDistance = Mathf.Clamp(_targetDistance - Mathf.Sign(scroll) * zoomSensitivity, minDistance, maxDistance);
            }
#else
            if (Input.GetMouseButton(1) || Input.GetMouseButton(2))
            {
                _targetYaw += Input.GetAxis("Mouse X") * orbitSensitivity * 15f;
                _targetPitch = Mathf.Clamp(_targetPitch - Input.GetAxis("Mouse Y") * orbitSensitivity * 15f, minPitch, maxPitch);
            }

            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f)
            {
                _targetDistance = Mathf.Clamp(_targetDistance - scroll * zoomSensitivity * 10f, minDistance, maxDistance);
            }
#endif
        }

        private void SnapToTarget()
        {
            _currentPivot = _targetPivot;
            _currentDistance = _targetDistance;
            _currentPitch = _targetPitch;
            _currentYaw = _targetYaw;
            ApplyOrbitTransform();
        }

        private void ApplyOrbitTransform()
        {
            Quaternion rot = Quaternion.Euler(_currentPitch, _currentYaw, 0f);
            Vector3 offset = rot * new Vector3(0f, 0f, -_currentDistance);
            transform.position = _currentPivot + offset;
            transform.LookAt(_currentPivot);
        }
    }
}
