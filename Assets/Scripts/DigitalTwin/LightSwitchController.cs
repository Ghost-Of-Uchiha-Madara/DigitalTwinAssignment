using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwin
{
    /// <summary>
    /// Automatically triggers and smoothly fades interior lighting (lightSwitch)
    /// when transitioning between exterior Overview and Interior / Roof-Lift views.
    /// </summary>
    public class LightSwitchController : MonoBehaviour
    {
        [SerializeField] private List<Light> interiorLights = new List<Light>();
        [SerializeField] private float targetIntensity = 3.5f;
        [SerializeField] private float fadeSpeed = 4f;

        public bool IsOn { get; private set; }

        private float _currentWeight;
        private float _targetWeight;

        public void ConfigureLights(List<Light> lights, float intensity = 3.5f)
        {
            interiorLights = lights ?? new List<Light>();
            targetIntensity = intensity;
            ApplyWeight(_currentWeight);
        }

        public void SetInteriorLights(bool on, bool immediate = false)
        {
            IsOn = on;
            _targetWeight = on ? 1f : 0f;

            if (immediate)
            {
                _currentWeight = _targetWeight;
                ApplyWeight(_currentWeight);
            }
        }

        private void Update()
        {
            if (Mathf.Approximately(_currentWeight, _targetWeight)) return;

            _currentWeight = Mathf.MoveTowards(_currentWeight, _targetWeight, fadeSpeed * Time.deltaTime);
            ApplyWeight(_currentWeight);
        }

        private void ApplyWeight(float weight)
        {
            bool active = weight > 0.01f;
            float intensity = targetIntensity * weight;
            for (int i = 0; i < interiorLights.Count; i++)
            {
                Light l = interiorLights[i];
                if (l == null) continue;
                l.enabled = active;
                l.intensity = intensity;
            }
        }
    }
}
