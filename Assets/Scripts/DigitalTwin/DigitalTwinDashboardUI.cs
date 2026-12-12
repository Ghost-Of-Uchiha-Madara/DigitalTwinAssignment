using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwin
{
    /// <summary>
    /// UI Toolkit controller for the Digital Twin Dashboard (Factory Overview, ZoneUI,
    /// Top Navigation Bar, Real-Time Weather Footer, and CCTV Feed Banner).
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class DigitalTwinDashboardUI : MonoBehaviour
    {
        [SerializeField] private UIDocument uiDocument;
        [SerializeField] private DigitalTwinManager manager;

        private VisualElement _root;
        private VisualElement _overviewPanel;
        private VisualElement _interiorReportPanel;
        private VisualElement _zonePanel;
        private VisualElement _cctvBanner;

        // Top nav buttons
        private Button _btnHome;
        private Button _btnInterior;
        private readonly Dictionary<string, Button> _zoneButtons = new Dictionary<string, Button>();
        private readonly Dictionary<string, Button> _camButtons = new Dictionary<string, Button>();

        // Overview elements
        private Label _overviewTitle;
        private Label _kpiProduction;
        private Label _kpiEfficiency;
        private Label _kpiPower;
        private Label _kpiAlerts;
        private Label _progressSummary;
        private VisualElement _progressFill;
        private DtDonutChartElement _donutChart;
        private Label _donutTotal;
        private Label _legendRunning;
        private Label _legendIdle;
        private Label _legendFault;
        private Label _legendOffline;
        private DtBarChartElement _zoneBarChart;
        private Label _tooltipStatus;
        private Label _footfallOccupancy;
        private Label _weatherLabel;
        private Label _indoorSensors;

        // Zone elements
        private Label _zoneTitle;
        private Label _zoneTotal;
        private Label _zoneRunning;
        private Label _zoneIdle;
        private Label _zoneFault;
        private Label _zoneRate;
        private Label _zoneDelta;
        private DtSparklineElement _zoneSparkline;
        private Label _zoneTemp;
        private Label _zoneVib;
        private Label _zonePower;
        private Label _zoneOccupancyLabel;
        private Label _zonePeakHours;
        private Slider _zoneOccupancySlider;
        private Label _trendTitle;
        private Button _btnTrendMode;
        private DtAreaChartElement _zoneTrendChart;

        // CCTV banner
        private Label _cctvBannerLabel;

        private bool _showOccupancyTrend;
        private ZoneTelemetryData _displayedZone;

        private static readonly Color[] DonutColors =
        {
            new Color(0.23f, 0.82f, 0.39f, 1f),
            new Color(0.96f, 0.68f, 0.12f, 1f),
            new Color(0.92f, 0.29f, 0.29f, 1f),
            new Color(0.58f, 0.61f, 0.66f, 1f)
        };

        private void Awake()
        {
            if (uiDocument == null) uiDocument = GetComponent<UIDocument>();
            if (manager == null) manager = FindFirstObjectByType<DigitalTwinManager>();
        }

        private void OnEnable()
        {
            if (manager != null)
            {
                manager.OnViewModeChanged += HandleViewModeChanged;
                manager.OnZoneSelected += HandleZoneSelected;
                manager.OnCctvSelected += HandleCctvSelected;
                manager.OnWeatherUpdated += HandleWeatherUpdated;
            }
            ZoneCameraAngle.ON_CameraFeed_CLICK += HandleCameraFeedClick;

            BindUIElements();
        }

        private void OnDisable()
        {
            if (manager != null)
            {
                manager.OnViewModeChanged -= HandleViewModeChanged;
                manager.OnZoneSelected -= HandleZoneSelected;
                manager.OnCctvSelected -= HandleCctvSelected;
                manager.OnWeatherUpdated -= HandleWeatherUpdated;
            }
            ZoneCameraAngle.ON_CameraFeed_CLICK -= HandleCameraFeedClick;
        }

        private void Start()
        {
            RefreshOverviewUI();
            HandleViewModeChanged(manager != null ? manager.CurrentMode : DigitalTwinViewMode.Overview);
        }

        private void BindUIElements()
        {
            if (uiDocument == null) return;
            _root = uiDocument.rootVisualElement;
            if (_root == null) return;

            _overviewPanel = _root.Q<VisualElement>("OverviewPanel");
            _interiorReportPanel = _root.Q<VisualElement>("InteriorReportPanel");
            _zonePanel = _root.Q<VisualElement>("ZonePanel");
            _cctvBanner = _root.Q<VisualElement>("CctvBanner");

            _btnHome = _root.Q<Button>("BtnHome");
            _btnInterior = _root.Q<Button>("BtnInterior");
            if (_btnHome != null) _btnHome.clicked += () => manager?.GoToOverview(false);
            if (_btnInterior != null) _btnInterior.clicked += () => manager?.GoToInteriorView();

            BindZoneButton("BtnZoneAssembly", "Assembly");
            BindZoneButton("BtnZonePackaging", "Packaging");
            BindZoneButton("BtnZoneInspection", "Inspection");
            BindZoneButton("BtnZoneStorage", "Storage");

            BindCamButton("BtnCam01", "CAM-01");
            BindCamButton("BtnCam02", "CAM-02");
            BindCamButton("BtnCam03", "CAM-03");
            BindCamButton("BtnCam04", "CAM-04");

            var btnCloseOverview = _root.Q<Button>("BtnCloseOverview");
            if (btnCloseOverview != null)
                btnCloseOverview.clicked += () => { if (_overviewPanel != null) _overviewPanel.style.display = DisplayStyle.None; };

            var btnCloseInterior = _root.Q<Button>("BtnCloseInterior");
            if (btnCloseInterior != null)
                btnCloseInterior.clicked += () => manager?.GoToOverview(false);

            var btnInteriorHome = _root.Q<Button>("BtnInteriorReturnHome");
            if (btnInteriorHome != null)
                btnInteriorHome.clicked += () => manager?.GoToOverview(false);

            BindBayButton("BtnBayAssembly", "Assembly");
            BindBayButton("BtnBayPackaging", "Packaging");
            BindBayButton("BtnBayInspection", "Inspection");
            BindBayButton("BtnBayStorage", "Storage");

            var btnCloseZone = _root.Q<Button>("BtnCloseZone");
            if (btnCloseZone != null)
                btnCloseZone.clicked += () => manager?.GoToOverview(false);

            var btnCctvHome = _root.Q<Button>("BtnCctvReturnHome");
            if (btnCctvHome != null)
                btnCctvHome.clicked += () => manager?.GoToOverview(false);

            // Overview bindings
            _overviewTitle = _root.Q<Label>("OverviewHeaderTitle");
            _kpiProduction = _root.Q<Label>("KpiProductionValue");
            _kpiEfficiency = _root.Q<Label>("KpiEfficiencyValue");
            _kpiPower = _root.Q<Label>("KpiPowerValue");
            _kpiAlerts = _root.Q<Label>("KpiAlertsValue");
            _progressSummary = _root.Q<Label>("ProgressSummaryLabel");
            _progressFill = _root.Q<VisualElement>("ProgressFill");
            _donutChart = _root.Q<DtDonutChartElement>("DonutChart");
            _donutTotal = _root.Q<Label>("DonutTotalValue");
            _legendRunning = _root.Q<Label>("LegendRunning");
            _legendIdle = _root.Q<Label>("LegendIdle");
            _legendFault = _root.Q<Label>("LegendFault");
            _legendOffline = _root.Q<Label>("LegendOffline");
            _zoneBarChart = _root.Q<DtBarChartElement>("ZoneBarChart");
            _tooltipStatus = _root.Q<Label>("TooltipStatusLabel");
            _footfallOccupancy = _root.Q<Label>("FootfallOccupancyLabel");
            _weatherLabel = _root.Q<Label>("WeatherValueLabel");
            _indoorSensors = _root.Q<Label>("IndoorSensorsLabel");

            // Zone bindings
            _zoneTitle = _root.Q<Label>("ZoneHeaderTitle");
            _zoneTotal = _root.Q<Label>("ZoneTotalValue");
            _zoneRunning = _root.Q<Label>("ZoneRunningValue");
            _zoneIdle = _root.Q<Label>("ZoneIdleValue");
            _zoneFault = _root.Q<Label>("ZoneFaultValue");
            _zoneRate = _root.Q<Label>("ZoneRateValue");
            _zoneDelta = _root.Q<Label>("ZoneRateDelta");
            _zoneSparkline = _root.Q<DtSparklineElement>("ZoneSparkline");
            _zoneTemp = _root.Q<Label>("ZoneTempValue");
            _zoneVib = _root.Q<Label>("ZoneVibValue");
            _zonePower = _root.Q<Label>("ZonePowerValue");
            _zoneOccupancyLabel = _root.Q<Label>("ZoneOccupancyLabel");
            _zonePeakHours = _root.Q<Label>("ZonePeakHoursLabel");
            _zoneOccupancySlider = _root.Q<Slider>("ZoneOccupancySlider");
            _trendTitle = _root.Q<Label>("TrendTitleLabel");
            _btnTrendMode = _root.Q<Button>("BtnTrendMode");
            _zoneTrendChart = _root.Q<DtAreaChartElement>("ZoneTrendChart");

            if (_zoneOccupancySlider != null)
            {
                _zoneOccupancySlider.RegisterValueChangedCallback(evt =>
                {
                    if (_displayedZone == null) return;
                    _displayedZone.currentOccupancy = Mathf.RoundToInt(evt.newValue);
                    if (_zoneOccupancyLabel != null)
                        _zoneOccupancyLabel.text = $"Occupancy: {_displayedZone.currentOccupancy} / {_displayedZone.maxOccupancy}";
                });
            }

            if (_btnTrendMode != null)
            {
                _btnTrendMode.clicked += () =>
                {
                    _showOccupancyTrend = !_showOccupancyTrend;
                    _btnTrendMode.text = _showOccupancyTrend ? "Occupancy  ▾" : "Last 1 Hour  ▾";
                    if (_displayedZone != null) RefreshZoneChart(_displayedZone);
                };
            }

            _cctvBannerLabel = _root.Q<Label>("CctvBannerLabel");
        }

        private void BindZoneButton(string buttonName, string zoneId)
        {
            var btn = _root.Q<Button>(buttonName);
            if (btn == null) return;
            _zoneButtons[zoneId] = btn;
            btn.clicked += () => manager?.SelectZone(zoneId);
        }

        private void BindBayButton(string buttonName, string zoneId)
        {
            var btn = _root.Q<Button>(buttonName);
            if (btn != null) btn.clicked += () => manager?.SelectZone(zoneId);
        }

        private void BindCamButton(string buttonName, string camId)
        {
            var btn = _root.Q<Button>(buttonName);
            if (btn == null) return;
            _camButtons[camId] = btn;
            btn.clicked += () =>
            {
                if (manager == null || manager.CctvViewpoints == null) return;
                for (int i = 0; i < manager.CctvViewpoints.Count; i++)
                {
                    if (string.Equals(manager.CctvViewpoints[i].CameraId, camId, StringComparison.OrdinalIgnoreCase))
                    {
                        manager.SelectCctv(manager.CctvViewpoints[i]);
                        break;
                    }
                }
            };
        }

        public void RefreshOverviewUI()
        {
            if (manager == null || manager.OverviewData == null || _root == null) return;

            var d = manager.OverviewData;
            if (_kpiProduction != null) _kpiProduction.text = $"{d.totalProductionPcs:N0} pcs";
            if (_kpiEfficiency != null) _kpiEfficiency.text = $"{d.efficiencyPercent:0}%";
            if (_kpiPower != null) _kpiPower.text = $"{d.totalPowerKw:0} kW";
            if (_kpiAlerts != null) _kpiAlerts.text = d.activeAlerts.ToString();

            float pct = d.dailyTargetPcs > 0 ? Mathf.Clamp01((float)d.totalProductionPcs / d.dailyTargetPcs) : 0f;
            if (_progressSummary != null)
                _progressSummary.text = $"Today: {d.totalProductionPcs:N0} / {d.dailyTargetPcs:N0} pcs ({Mathf.RoundToInt(pct * 100f)}%)";
            if (_progressFill != null)
                _progressFill.style.width = Length.Percent(pct * 100f);

            var ms = d.machineStatus;
            if (_donutChart != null)
                _donutChart.SetData(new float[] { ms.running, ms.idle, ms.fault, ms.offline }, DonutColors);
            if (_donutTotal != null) _donutTotal.text = ms.Total.ToString();
            if (_legendRunning != null) _legendRunning.text = ms.running.ToString();
            if (_legendIdle != null) _legendIdle.text = ms.idle.ToString();
            if (_legendFault != null) _legendFault.text = ms.fault.ToString();
            if (_legendOffline != null) _legendOffline.text = ms.offline.ToString();

            if (_zoneBarChart != null && manager.Zones != null && manager.Zones.Count > 0)
            {
                var barVals = new List<float>();
                var barLabels = new List<string>();
                for (int i = 0; i < manager.Zones.Count && i < 4; i++)
                {
                    barVals.Add(manager.Zones[i].productionRatePcsHr);
                    barLabels.Add(manager.Zones[i].zoneId);
                }
                _zoneBarChart.SetData(barVals, barLabels);
            }

            if (_footfallOccupancy != null)
                _footfallOccupancy.text = $"Footfall: {d.facilityFootfallToday} | Occ: {d.currentOccupancy}/{d.maxOccupancy}";
            if (_indoorSensors != null)
                _indoorSensors.text = $"Indoor: {d.indoorTempC:0.0}°C | {d.indoorHumidityPercent:0}% RH | AQI {d.airQualityIndex}";

            if (manager.CurrentWeather != null)
                HandleWeatherUpdated(manager.CurrentWeather);
        }

        private void HandleViewModeChanged(DigitalTwinViewMode mode)
        {
            if (_overviewPanel != null)
                _overviewPanel.style.display = mode == DigitalTwinViewMode.Overview ? DisplayStyle.Flex : DisplayStyle.None;

            if (_interiorReportPanel != null)
                _interiorReportPanel.style.display = mode == DigitalTwinViewMode.Interior ? DisplayStyle.Flex : DisplayStyle.None;

            if (_zonePanel != null)
                _zonePanel.style.display = mode == DigitalTwinViewMode.ZoneFocus ? DisplayStyle.Flex : DisplayStyle.None;

            if (_cctvBanner != null)
                _cctvBanner.style.display = mode == DigitalTwinViewMode.CCTV ? DisplayStyle.Flex : DisplayStyle.None;

            if (_overviewTitle != null)
                _overviewTitle.text = "Factory Overview";

            if (_tooltipStatus != null)
                _tooltipStatus.text = "Exterior Overview • Roof Intact";

            if (_btnHome != null) _btnHome.EnableInClassList("nav-btn--active", mode == DigitalTwinViewMode.Overview);
            if (_btnInterior != null) _btnInterior.EnableInClassList("nav-btn--active", mode == DigitalTwinViewMode.Interior);

            foreach (var kv in _zoneButtons)
            {
                bool active = mode == DigitalTwinViewMode.ZoneFocus && manager?.ActiveZone?.zoneId == kv.Key;
                kv.Value.EnableInClassList("nav-pill--active", active);
            }
            foreach (var kv in _camButtons)
            {
                bool active = mode == DigitalTwinViewMode.CCTV && manager?.ActiveCctv?.CameraId == kv.Key;
                kv.Value.EnableInClassList("nav-pill--active", active);
            }

            if (mode == DigitalTwinViewMode.Overview || mode == DigitalTwinViewMode.Interior)
            {
                RefreshOverviewUI();
            }
        }

        private void HandleZoneSelected(ZoneTelemetryData zone)
        {
            if (zone == null) return;
            _displayedZone = zone;

            if (_zoneTitle != null) _zoneTitle.text = zone.displayName;
            if (_zoneTotal != null) _zoneTotal.text = zone.totalMachines.ToString();
            if (_zoneRunning != null) _zoneRunning.text = zone.runningMachines.ToString();
            if (_zoneIdle != null) _zoneIdle.text = zone.idleMachines.ToString();
            if (_zoneFault != null) _zoneFault.text = zone.faultMachines.ToString();

            if (_zoneRate != null) _zoneRate.text = $"{zone.productionRatePcsHr:N0}";
            if (_zoneDelta != null)
            {
                string sign = zone.rateDeltaPercent >= 0f ? "▲ +" : "▼ ";
                _zoneDelta.text = $"{sign}{zone.rateDeltaPercent:0.0}%";
                _zoneDelta.style.color = zone.rateDeltaPercent >= 0f
                    ? new Color(0.24f, 0.88f, 0.40f, 1f)
                    : new Color(0.95f, 0.35f, 0.35f, 1f);
            }

            if (_zoneSparkline != null) _zoneSparkline.SetData(zone.outputTrend);
            if (_zoneTemp != null) _zoneTemp.text = $"{zone.temperatureC:0.0} °C";
            if (_zoneVib != null) _zoneVib.text = $"{zone.vibrationMmS:0.00} mm/s";
            if (_zonePower != null) _zonePower.text = $"{zone.powerKw:0.0} kW";

            if (_zoneOccupancySlider != null)
            {
                _zoneOccupancySlider.lowValue = 0f;
                _zoneOccupancySlider.highValue = Mathf.Max(1f, zone.maxOccupancy);
                _zoneOccupancySlider.SetValueWithoutNotify(zone.currentOccupancy);
            }
            if (_zoneOccupancyLabel != null)
                _zoneOccupancyLabel.text = $"Occupancy: {zone.currentOccupancy} / {zone.maxOccupancy}";
            if (_zonePeakHours != null)
                _zonePeakHours.text = $"Peak: {zone.peakHours}";

            RefreshZoneChart(zone);
        }

        private void RefreshZoneChart(ZoneTelemetryData zone)
        {
            if (_zoneTrendChart == null || zone == null) return;
            if (_showOccupancyTrend)
            {
                if (_trendTitle != null) _trendTitle.text = "Occupancy Trend";
                _zoneTrendChart.SetData(zone.occupancyTrend, zone.trendLabels, Mathf.Max(10f, zone.maxOccupancy));
            }
            else
            {
                if (_trendTitle != null) _trendTitle.text = "Output Trend";
                _zoneTrendChart.SetData(zone.outputTrend, zone.trendLabels, 1250f);
            }
        }

        private void HandleCctvSelected(ZoneCameraAngle cam)
        {
            if (_cctvBannerLabel != null && cam != null)
            {
                _cctvBannerLabel.text = $"LIVE CCTV: {cam.CameraId} — {cam.DisplayName} (Pitch {cam.Pitch:0}°, Yaw {cam.Yaw:0}°) • {cam.StreamUrl}";
            }
        }

        private void HandleCameraFeedClick(ZoneCameraAngle cam)
        {
            if (_cctvBannerLabel != null && cam != null)
            {
                _cctvBannerLabel.text = $"LIVE CCTV [ON_CameraFeed_CLICK]: {cam.CameraId} — {cam.DisplayName} • {cam.StreamUrl}";
            }
        }

        private void HandleWeatherUpdated(WeatherData weather)
        {
            if (_weatherLabel == null || weather == null) return;
            _weatherLabel.text = $"Weather ({weather.locationName}): {weather.temperatureC:0.0}°C | {weather.humidityPercent:0}% RH | {weather.conditionText}";
        }
    }
}
