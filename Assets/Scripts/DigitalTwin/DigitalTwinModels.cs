using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwin
{
    public enum DigitalTwinViewMode
    {
        Overview,
        Interior,
        ZoneFocus,
        CCTV
    }

    [Serializable]
    public class MachineStatusSummary
    {
        public int running = 16;
        public int idle = 2;
        public int fault = 2;
        public int offline = 2;

        public int Total => running + idle + fault + offline;
    }

    [Serializable]
    public class FacilityOverviewData
    {
        public int totalProductionPcs = 12450;
        public int dailyTargetPcs = 13000;
        public float efficiencyPercent = 92f;
        public float totalPowerKw = 320f;
        public int activeAlerts = 2;

        // Facility footfall & occupancy (per requirements)
        public int facilityFootfallToday = 148;
        public int currentOccupancy = 42;
        public int maxOccupancy = 60;

        // Indoor environmental sensors
        public float indoorTempC = 24.6f;
        public float indoorHumidityPercent = 48f;
        public int airQualityIndex = 34;

        public MachineStatusSummary machineStatus = new MachineStatusSummary();
    }

    [Serializable]
    public class ZoneTelemetryData
    {
        public string zoneId;
        public string displayName;
        public Transform focusTarget;
        public float cameraDistance = 16f;
        public float cameraPitch = 38f;
        public float cameraYaw = -35f;

        // Machine counts
        public int totalMachines = 16;
        public int runningMachines = 14;
        public int idleMachines = 2;
        public int faultMachines = 0;

        // Production & sensor metrics (matching Test Ui.png)
        public float productionRatePcsHr = 1150f;
        public float rateDeltaPercent = 3.8f;
        public float temperatureC = 28.4f;
        public float vibrationMmS = 0.12f;
        public float powerKw = 6.8f;

        // ZoneUI occupancy & peak hours (per requirements)
        public int currentOccupancy = 14;
        public int maxOccupancy = 20;
        public string peakHours = "10:00 - 14:00";
        public string[] trendLabels = { "11:00", "11:10", "11:20", "11:30", "11:40", "11:50", "12:00" };
        public float[] outputTrend = { 610f, 760f, 830f, 910f, 975f, 1060f, 1150f };
        public float[] occupancyTrend = { 9f, 11f, 13f, 15f, 16f, 14f, 14f };
    }

    [Serializable]
    public class WeatherData
    {
        public bool isLoaded;
        public bool hasError;
        public string errorMessage;
        public string locationName = "Factory Site";
        public float temperatureC;
        public float humidityPercent;
        public int weatherCode;
        public string conditionText = "Loading...";
        public float windSpeedKmh;
        public DateTime lastUpdatedUtc;
    }
}
