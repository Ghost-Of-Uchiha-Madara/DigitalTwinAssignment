# Factory Digital Twin (Unity 6 LTS + URP)

An interactive 3D **Factory Digital Twin** built in **Unity 6 LTS (`6000.3.10f1`)** using the **Universal Render Pipeline (URP)** and **UI Toolkit**, featuring live facility telemetry, Timeline-driven roof-lift interior inspection, zone-level analytics, CCTV viewpoints, and real-time Open-Meteo weather integration.

---

## Key Features

1. **Home / Overview View (Default)**
   - Exterior 3D view of the factory with the roof intact (`FactoryModel` from `Assets/Test/factory_.fbx`).
   - **Factory Overview Dashboard** built with UI Toolkit (`UIDocument`, UXML/USS, and `Painter2D` vector graphics):
     - KPI summary strip (`Production`, `Efficiency`, `Power`, `Active Alerts`)
     - `Production Progress` bar
     - `Machine Status` donut chart (`Running`, `Idle`, `Fault`, `Offline`)
     - `Zone Output (pcs/hr)` bar chart (`Assembly`, `Packaging`, `Inspection`, `Storage`)
     - Facility tooltip, overall footfall & occupancy status, and indoor environmental sensor overview.

2. **Interior / Roof-Lift View**
   - Smoothly lifts the factory roof (`Roof_Control`) straight up via `PlayableDirector` (`RoofLiftTimeline.playable`) and `RoofTimelineController`.
   - Automatically fades in interior bay lighting via `LightSwitchController` (`lightSwitch`).
   - Displays the **Interior Facility Report** panel with roof/lighting/HVAC status, clickable single-floor bay directory, and environmental/safety summary.
   - Smoothly reverses back to the closed exterior view when clicking **Home / Overview** or **Return to Home**.

3. **Zone / Station Views (Focused Inspection)**
   - Focuses and orbits the camera onto each bay (`Assembly`, `Packaging`, `Inspection`, `Storage`).
   - Opens **ZoneUI** with machine counts, `Production Rate` + sparkline, sensor cards (`Temp`, `Vibration`, `Power`), interactive **Occupancy** slider, **Peak Hours**, and an **Output Trend / Occupancy Trend** area chart.

4. **Camera / CCTV Viewpoints**
   - Positions the virtual camera to configured CCTV viewpoints (`CAM-01`–`CAM-04`) using custom pitch/yaw angles via `ZoneCameraAngle`.
   - Clicking a CCTV viewpoint triggers `ON_CameraFeed_CLICK` (with WebGL JS bridge hook `NotifyWebCameraFeedClick` and in-app live CCTV banner).

5. **Real-Time Weather Integration (Open-Meteo API)**
   - `WeatherService` uses `UnityWebRequest` to fetch live temperature, relative humidity, wind speed, and WMO weather condition from the open-source **Open-Meteo** API (`https://api.open-meteo.com/v1/forecast`), displaying it alongside indoor sensor stats on the overview UI.

---

## Setup & Build Instructions

### Prerequisites
- **Unity 6 LTS** (`6000.3.10f1` or compatible Unity 6000.3+ LTS)
- **Universal Render Pipeline (URP)** (`com.unity.render-pipelines.universal` `17.3.0`)
- **Unity Input System** (`com.unity.inputsystem` `1.18.0`)

### Running in the Unity Editor
1. Clone this repository and open the project folder in **Unity Hub** using **Unity `6000.3.10f1`**.
2. Open the main scene:
   `Assets/Scenes/FactoryDigitalTwin.unity`
3. Press **Play** in the Unity Editor:
   - Use the top navigation bar to switch between **Home / Overview**, **Interior (Roof-Lift)**, **Zones** (`Assembly`, `Packaging`, `Inspection`, `Storage`), and **CCTV** (`CAM-01`–`CAM-04`).
   - Hold **Right Mouse Button** (or Middle Mouse Button) to orbit the camera and **Scroll Wheel** to zoom.

### Building
1. Open **File > Build Profiles** (or **Build Settings**).
2. Confirm `Assets/Scenes/FactoryDigitalTwin.unity` is in the **Scene List**.
3. Select your target platform (e.g., **Windows** or **WebGL**) and click **Build** / **Build And Run**.

---

## Implementation Overview

- **Architecture (`DigitalTwinManager`):** Central coordinator managing `DigitalTwinViewMode` (`Overview`, `Interior`, `ZoneFocus`, `CCTV`), camera transitions, roof Timeline state, interior lighting, zone telemetry, CCTV viewpoints, and weather updates via C# events.
- **UI Toolkit + `Painter2D` (`Assets/UI/` & `DigitalTwinVectorElements.cs`):** Replaced procedural runtime uGUI with declarative UXML/USS (`DigitalTwinDashboard.uxml`, `DigitalTwinDashboard.uss`, `DigitalTwinPanelSettings.asset`) and custom `[UxmlElement]` `Painter2D` controls (`DtIconElement`, `DtDonutChartElement`, `DtBarChartElement`, `DtSparklineElement`, `DtAreaChartElement`) for crisp, resolution-independent dark-glass dashboards.
- **Camera & Lighting (`DigitalTwinCameraController`, `LightSwitchController`):** Exponential-damped camera transitions between exterior, interior, zone-focus, and locked CCTV angles, paired with smooth interior point-light fading.

---

## Project Structure

```text
Assets/
├── Scenes/
│   └── FactoryDigitalTwin.unity       # Main Digital Twin scene
├── Scripts/DigitalTwin/
│   ├── DigitalTwinManager.cs          # Central state & event coordinator
│   ├── DigitalTwinModels.cs           # Telemetry, zone, and weather data models
│   ├── DigitalTwinCameraController.cs # Orbit, zoom, zone focus & CCTV camera
│   ├── DigitalTwinDashboardUI.cs      # UI Toolkit controller & bindings
│   ├── DigitalTwinVectorElements.cs   # Custom Painter2D charts & vector icons
│   ├── RoofTimelineController.cs      # Roof-lift Timeline & straight-up lift
│   ├── LightSwitchController.cs       # Interior lighting fade controller
│   ├── WeatherService.cs              # Open-Meteo UnityWebRequest client
│   └── ZoneCameraAngle.cs             # CCTV pitch/yaw & ON_CameraFeed_CLICK
├── Settings/                          # URP & Volume profiles
├── Test/                              # Source FBX, requirements & UI reference
├── Timelines/                         # RoofLiftTimeline.playable & RoofLiftAnim.anim
└── UI/                                # UXML, USS & PanelSettings
```
