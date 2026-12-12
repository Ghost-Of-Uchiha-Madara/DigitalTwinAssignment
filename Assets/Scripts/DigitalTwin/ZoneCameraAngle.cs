using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;

namespace DigitalTwin
{
    /// <summary>
    /// Represents a CCTV camera viewpoint with custom pitch/yaw angles.
    /// Clicking a camera icon triggers ON_CameraFeed_CLICK for the web interface / UI.
    /// </summary>
    public class ZoneCameraAngle : MonoBehaviour
    {
        [Header("CCTV Identity")]
        [SerializeField] private string cameraId = "CAM-01";
        [SerializeField] private string displayName = "Assembly Overview CCTV";
        [SerializeField] private string zoneId = "Assembly";
        [SerializeField] private string streamUrl = "https://stream.example.local/cctv/cam-01";

        [Header("Camera Angle")]
        [Range(-85f, 85f)]
        [SerializeField] private float pitch = 24f;
        [Range(-180f, 180f)]
        [SerializeField] private float yaw = 45f;

        [Header("Events")]
        [SerializeField] private UnityEvent<string> onCameraFeedClickUnityEvent;

        public static event Action<ZoneCameraAngle> ON_CameraFeed_CLICK;

        public string CameraId => cameraId;
        public string DisplayName => displayName;
        public string ZoneId => zoneId;
        public string StreamUrl => streamUrl;
        public float Pitch => pitch;
        public float Yaw => yaw;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void NotifyWebCameraFeedClick(string cameraId, string streamUrl);
#endif

        public void Configure(string id, string label, string zone, float camPitch, float camYaw, string url = "")
        {
            cameraId = id;
            displayName = label;
            zoneId = zone;
            pitch = camPitch;
            yaw = camYaw;
            if (!string.IsNullOrEmpty(url))
            {
                streamUrl = url;
            }
        }

        public Quaternion GetWorldRotation()
        {
            return Quaternion.Euler(pitch, yaw, 0f);
        }

        public void TriggerCameraFeedClick()
        {
            Debug.Log($"[ON_CameraFeed_CLICK] Camera={cameraId} ({displayName}), Zone={zoneId}, Pitch={pitch:F1}, Yaw={yaw:F1}, Stream={streamUrl}");
            ON_CameraFeed_CLICK?.Invoke(this);
            onCameraFeedClickUnityEvent?.Invoke(cameraId);

#if UNITY_WEBGL && !UNITY_EDITOR
            try
            {
                NotifyWebCameraFeedClick(cameraId, streamUrl);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[ZoneCameraAngle] WebGL bridge not available: {ex.Message}");
            }
#endif
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 0.35f);
            Vector3 dir = GetWorldRotation() * Vector3.forward;
            Gizmos.DrawRay(transform.position, dir * 4f);
        }
    }
}
