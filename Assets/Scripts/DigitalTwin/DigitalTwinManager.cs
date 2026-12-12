using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwin
{
    /// <summary>
    /// Central coordinator for Digital Twin view modes, roof Timeline state,
    /// interior lighting, zone selection, CCTV viewpoints, and telemetry data.
    /// </summary>
    public class DigitalTwinManager : MonoBehaviour
    {
        public static DigitalTwinManager Instance { get; private set; }

        [Header("Scene Controllers")]
        [SerializeField] private DigitalTwinCameraController cameraController;
        [SerializeField] private RoofTimelineController roofTimelineController;
        [SerializeField] private LightSwitchController lightSwitchController;
        [SerializeField] private WeatherService weatherService;

        [Header("Telemetry & Zones")]
        [SerializeField] private FacilityOverviewData overviewData = new FacilityOverviewData();
        [SerializeField] private List<ZoneTelemetryData> zones = new List<ZoneTelemetryData>();
        [SerializeField] private List<ZoneCameraAngle> cctvViewpoints = new List<ZoneCameraAngle>();

        public DigitalTwinViewMode CurrentMode { get; private set; } = DigitalTwinViewMode.Overview;
        public ZoneTelemetryData ActiveZone { get; private set; }
        public ZoneCameraAngle ActiveCctv { get; private set; }

        public FacilityOverviewData OverviewData => overviewData;
        public IReadOnlyList<ZoneTelemetryData> Zones => zones;
        public IReadOnlyList<ZoneCameraAngle> CctvViewpoints => cctvViewpoints;
        public WeatherData CurrentWeather => weatherService != null ? weatherService.LatestWeather : null;

        public event Action<DigitalTwinViewMode> OnViewModeChanged;
        public event Action<ZoneTelemetryData> OnZoneSelected;
        public event Action<ZoneCameraAngle> OnCctvSelected;
        public event Action<WeatherData> OnWeatherUpdated;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (zones.Count == 0)
            {
                SeedDefaultZones();
            }
        }

        private void OnEnable()
        {
            if (weatherService != null)
            {
                weatherService.OnWeatherFetched += HandleWeatherFetched;
            }
        }

        private void OnDisable()
        {
            if (weatherService != null)
            {
                weatherService.OnWeatherFetched -= HandleWeatherFetched;
            }
        }

        private void Start()
        {
            GoToOverview(immediate: true);
            if (weatherService != null)
            {
                weatherService.FetchWeather();
            }
        }

        public void ConfigureReferences(
            DigitalTwinCameraController camCtrl,
            RoofTimelineController roofCtrl,
            LightSwitchController lightCtrl,
            WeatherService weatherSvc,
            List<ZoneTelemetryData> zoneList,
            List<ZoneCameraAngle> cctvList)
        {
            cameraController = camCtrl;
            roofTimelineController = roofCtrl;
            lightSwitchController = lightCtrl;
            weatherService = weatherSvc;
            if (zoneList != null && zoneList.Count > 0)
            {
                zones = zoneList;
            }
            if (cctvList != null)
            {
                cctvViewpoints = cctvList;
            }
        }

        /// <summary>
        /// 1. Home / Overview View (Default): roof closed, exterior camera, interior lights off.
        /// </summary>
        public void GoToOverview(bool immediate = false)
        {
            CurrentMode = DigitalTwinViewMode.Overview;
            ActiveZone = null;
            ActiveCctv = null;

            if (roofTimelineController != null)
            {
                roofTimelineController.SetRoofOpen(false, immediate);
            }
            if (lightSwitchController != null)
            {
                lightSwitchController.SetInteriorLights(false, immediate);
            }
            if (cameraController != null)
            {
                cameraController.MoveToHomeView(immediate);
            }

            OnViewModeChanged?.Invoke(CurrentMode);
        }

        /// <summary>
        /// 2. Interior / Roof-Lift View: plays Timeline to lift roof and turns on interior lights.
        /// </summary>
        public void GoToInteriorView()
        {
            CurrentMode = DigitalTwinViewMode.Interior;
            ActiveZone = null;
            ActiveCctv = null;

            if (roofTimelineController != null)
            {
                roofTimelineController.SetRoofOpen(true, immediate: false);
            }
            if (lightSwitchController != null)
            {
                lightSwitchController.SetInteriorLights(true, immediate: false);
            }
            if (cameraController != null)
            {
                cameraController.MoveToInteriorOverview();
            }

            OnViewModeChanged?.Invoke(CurrentMode);
        }

        /// <summary>
        /// 3. Zone / Station View: lifts roof if needed, lights interior, and focuses camera on zone.
        /// </summary>
        public void SelectZone(string zoneId)
        {
            ZoneTelemetryData target = zones.Find(z => string.Equals(z.zoneId, zoneId, StringComparison.OrdinalIgnoreCase));
            if (target == null)
            {
                Debug.LogWarning($"[DigitalTwinManager] Zone '{zoneId}' not found.");
                return;
            }

            CurrentMode = DigitalTwinViewMode.ZoneFocus;
            ActiveZone = target;
            ActiveCctv = null;

            if (roofTimelineController != null)
            {
                roofTimelineController.SetRoofOpen(true, immediate: false);
            }
            if (lightSwitchController != null)
            {
                lightSwitchController.SetInteriorLights(true, immediate: false);
            }
            if (cameraController != null)
            {
                cameraController.FocusOnZone(target);
            }

            OnViewModeChanged?.Invoke(CurrentMode);
            OnZoneSelected?.Invoke(target);
        }

        /// <summary>
        /// 4. Camera / CCTV Viewpoint: positions virtual camera using ZoneCameraAngle pitch/yaw
        /// and triggers ON_CameraFeed_CLICK.
        /// </summary>
        public void SelectCctv(ZoneCameraAngle cctv)
        {
            if (cctv == null) return;

            CurrentMode = DigitalTwinViewMode.CCTV;
            ActiveCctv = cctv;

            if (roofTimelineController != null)
            {
                roofTimelineController.SetRoofOpen(true, immediate: false);
            }
            if (lightSwitchController != null)
            {
                lightSwitchController.SetInteriorLights(true, immediate: false);
            }
            if (cameraController != null)
            {
                cameraController.MoveToCctvAngle(cctv);
            }

            cctv.TriggerCameraFeedClick();
            OnViewModeChanged?.Invoke(CurrentMode);
            OnCctvSelected?.Invoke(cctv);
        }

        public void SelectCctvByIndex(int index)
        {
            if (index >= 0 && index < cctvViewpoints.Count)
            {
                SelectCctv(cctvViewpoints[index]);
            }
        }

        public void RefreshWeather()
        {
            if (weatherService != null)
            {
                weatherService.FetchWeather();
            }
        }

        private void HandleWeatherFetched(WeatherData weather)
        {
            OnWeatherUpdated?.Invoke(weather);
        }

        private void SeedDefaultZones()
        {
            zones = new List<ZoneTelemetryData>
            {
                new ZoneTelemetryData
                {
                    zoneId = "Assembly",
                    displayName = "Assembly Zone",
                    totalMachines = 16,
                    runningMachines = 14,
                    idleMachines = 2,
                    faultMachines = 0,
                    productionRatePcsHr = 1150f,
                    rateDeltaPercent = 3.8f,
                    temperatureC = 28.4f,
                    vibrationMmS = 0.12f,
                    powerKw = 6.8f,
                    currentOccupancy = 14,
                    maxOccupancy = 20,
                    peakHours = "10:00 - 14:00",
                    outputTrend = new[] { 610f, 760f, 830f, 910f, 975f, 1060f, 1150f },
                    occupancyTrend = new[] { 9f, 11f, 13f, 15f, 16f, 14f, 14f }
                },
                new ZoneTelemetryData
                {
                    zoneId = "Packaging",
                    displayName = "Packaging Zone",
                    totalMachines = 8,
                    runningMachines = 7,
                    idleMachines = 1,
                    faultMachines = 0,
                    productionRatePcsHr = 680f,
                    rateDeltaPercent = 2.1f,
                    temperatureC = 25.1f,
                    vibrationMmS = 0.09f,
                    powerKw = 4.2f,
                    currentOccupancy = 10,
                    maxOccupancy = 15,
                    peakHours = "11:00 - 16:00",
                    outputTrend = new[] { 420f, 490f, 540f, 590f, 620f, 650f, 680f },
                    occupancyTrend = new[] { 6f, 8f, 9f, 11f, 12f, 10f, 10f }
                },
                new ZoneTelemetryData
                {
                    zoneId = "Inspection",
                    displayName = "Inspection & QC",
                    totalMachines = 5,
                    runningMachines = 4,
                    idleMachines = 0,
                    faultMachines = 1,
                    productionRatePcsHr = 520f,
                    rateDeltaPercent = -1.4f,
                    temperatureC = 22.8f,
                    vibrationMmS = 0.04f,
                    powerKw = 2.9f,
                    currentOccupancy = 6,
                    maxOccupancy = 10,
                    peakHours = "09:00 - 12:00",
                    outputTrend = new[] { 560f, 550f, 540f, 530f, 515f, 525f, 520f },
                    occupancyTrend = new[] { 8f, 7f, 7f, 6f, 6f, 6f, 6f }
                },
                new ZoneTelemetryData
                {
                    zoneId = "Storage",
                    displayName = "Storage & Dispatch",
                    totalMachines = 6,
                    runningMachines = 5,
                    idleMachines = 1,
                    faultMachines = 0,
                    productionRatePcsHr = 390f,
                    rateDeltaPercent = 1.5f,
                    temperatureC = 21.5f,
                    vibrationMmS = 0.06f,
                    powerKw = 3.4f,
                    currentOccupancy = 8,
                    maxOccupancy = 12,
                    peakHours = "13:00 - 17:00",
                    outputTrend = new[] { 290f, 310f, 335f, 350f, 365f, 380f, 390f },
                    occupancyTrend = new[] { 5f, 6f, 7f, 7f, 8f, 8f, 8f }
                }
            };
        }
    }
}
