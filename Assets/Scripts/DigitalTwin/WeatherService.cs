using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;

namespace DigitalTwin
{
    /// <summary>
    /// Fetches real-time weather data from the open-source Open-Meteo API using UnityWebRequest.
    /// </summary>
    public class WeatherService : MonoBehaviour
    {
        [Header("Location Settings (Open-Meteo)")]
        [SerializeField] private string locationName = "Bengaluru Plant";
        [SerializeField] private double latitude = 12.9716;
        [SerializeField] private double longitude = 77.5946;
        [SerializeField] private float autoRefreshIntervalSeconds = 300f;

        public WeatherData LatestWeather { get; private set; } = new WeatherData();
        public event Action<WeatherData> OnWeatherFetched;

        private Coroutine _activeFetch;

        private void Start()
        {
            if (autoRefreshIntervalSeconds > 10f)
            {
                InvokeRepeating(nameof(FetchWeather), autoRefreshIntervalSeconds, autoRefreshIntervalSeconds);
            }
        }

        public void FetchWeather()
        {
            if (_activeFetch != null)
            {
                StopCoroutine(_activeFetch);
            }
            _activeFetch = StartCoroutine(FetchWeatherCoroutine());
        }

        private IEnumerator FetchWeatherCoroutine()
        {
            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m";

            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                request.timeout = 10;
                yield return request.SendWebRequest();

                WeatherData data = new WeatherData
                {
                    locationName = locationName,
                    lastUpdatedUtc = DateTime.UtcNow
                };

                if (request.result != UnityWebRequest.Result.Success)
                {
                    data.hasError = true;
                    data.errorMessage = request.error;
                    data.conditionText = "Offline / Cached";
                    data.temperatureC = 26.5f;
                    data.humidityPercent = 54f;
                    LatestWeather = data;
                    Debug.LogWarning($"[WeatherService] Open-Meteo request failed: {request.error}");
                    OnWeatherFetched?.Invoke(data);
                    yield break;
                }

                try
                {
                    OpenMeteoResponse parsed = JsonUtility.FromJson<OpenMeteoResponse>(request.downloadHandler.text);
                    if (parsed != null && parsed.current != null)
                    {
                        data.isLoaded = true;
                        data.hasError = false;
                        data.temperatureC = parsed.current.temperature_2m;
                        data.humidityPercent = parsed.current.relative_humidity_2m;
                        data.weatherCode = parsed.current.weather_code;
                        data.windSpeedKmh = parsed.current.wind_speed_10m;
                        data.conditionText = MapWmoWeatherCode(parsed.current.weather_code);
                    }
                    else
                    {
                        data.hasError = true;
                        data.errorMessage = "Empty weather payload";
                        data.conditionText = "Unavailable";
                    }
                }
                catch (Exception ex)
                {
                    data.hasError = true;
                    data.errorMessage = ex.Message;
                    data.conditionText = "Parse Error";
                }

                LatestWeather = data;
                OnWeatherFetched?.Invoke(data);
            }
        }

        public static string MapWmoWeatherCode(int code)
        {
            if (code == 0) return "Clear Sky";
            if (code <= 3) return "Partly Cloudy";
            if (code == 45 || code == 48) return "Foggy";
            if (code >= 51 && code <= 57) return "Drizzle";
            if (code >= 61 && code <= 67) return "Rain";
            if (code >= 71 && code <= 77) return "Snow";
            if (code >= 80 && code <= 82) return "Rain Showers";
            if (code >= 95) return "Thunderstorm";
            return "Cloudy";
        }

        [Serializable]
        private class OpenMeteoResponse
        {
            public OpenMeteoCurrent current;
        }

        [Serializable]
        private class OpenMeteoCurrent
        {
            public float temperature_2m;
            public float relative_humidity_2m;
            public int weather_code;
            public float wind_speed_10m;
        }
    }
}
