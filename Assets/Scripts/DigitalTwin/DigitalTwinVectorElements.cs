using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwin
{
    public enum DtIconType
    {
        Factory,
        FactoryBlue,
        Gear,
        BoltAmber,
        BoltGreen,
        Alert,
        Close,
        Robot,
        Machine,
        PlayBadge,
        PauseBadge,
        FaultBadge,
        Cube,
        Thermometer,
        Pulse,
        BarChart,
        Weather
    }

    [UxmlElement]
    public partial class DtIconElement : VisualElement
    {
        [UxmlAttribute]
        public DtIconType IconType
        {
            get => _iconType;
            set
            {
                if (_iconType == value) return;
                _iconType = value;
                MarkDirtyRepaint();
            }
        }

        private DtIconType _iconType = DtIconType.Factory;

        public DtIconElement()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += OnGenerateVisualContent;
        }

        private void OnGenerateVisualContent(MeshGenerationContext ctx)
        {
            Rect r = contentRect;
            if (r.width < 2f || r.height < 2f) return;

            var p = ctx.painter2D;
            float x = r.x;
            float y = r.y;
            float w = r.width;
            float h = r.height;
            float s = Mathf.Min(w, h);
            float ox = x + (w - s) * 0.5f;
            float oy = y + (h - s) * 0.5f;

            switch (_iconType)
            {
                case DtIconType.Factory:
                case DtIconType.FactoryBlue:
                {
                    Color col = _iconType == DtIconType.FactoryBlue
                        ? new Color(0.24f, 0.62f, 0.96f, 1f)
                        : new Color(0.76f, 0.82f, 0.89f, 1f);
                    p.fillColor = col;
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.10f, oy + s * 0.90f));
                    p.LineTo(new Vector2(ox + s * 0.10f, oy + s * 0.42f));
                    p.LineTo(new Vector2(ox + s * 0.36f, oy + s * 0.56f));
                    p.LineTo(new Vector2(ox + s * 0.36f, oy + s * 0.42f));
                    p.LineTo(new Vector2(ox + s * 0.62f, oy + s * 0.56f));
                    p.LineTo(new Vector2(ox + s * 0.62f, oy + s * 0.16f));
                    p.LineTo(new Vector2(ox + s * 0.84f, oy + s * 0.16f));
                    p.LineTo(new Vector2(ox + s * 0.84f, oy + s * 0.90f));
                    p.ClosePath();
                    p.Fill();
                    break;
                }
                case DtIconType.Gear:
                {
                    Color col = new Color(0.27f, 0.65f, 0.97f, 1f);
                    Vector2 c = new Vector2(ox + s * 0.5f, oy + s * 0.5f);
                    p.strokeColor = col;
                    p.lineWidth = s * 0.15f;
                    p.BeginPath();
                    p.Arc(c, s * 0.25f, 0f, 360f);
                    p.Stroke();

                    p.fillColor = col;
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * Mathf.PI * 0.25f;
                        Vector2 pt = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (s * 0.38f);
                        p.BeginPath();
                        p.Arc(pt, s * 0.08f, 0f, 360f);
                        p.Fill();
                    }
                    break;
                }
                case DtIconType.BoltAmber:
                case DtIconType.BoltGreen:
                {
                    p.fillColor = _iconType == DtIconType.BoltGreen
                        ? new Color(0.24f, 0.85f, 0.42f, 1f)
                        : new Color(0.96f, 0.72f, 0.16f, 1f);
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.58f, oy + s * 0.08f));
                    p.LineTo(new Vector2(ox + s * 0.22f, oy + s * 0.54f));
                    p.LineTo(new Vector2(ox + s * 0.48f, oy + s * 0.54f));
                    p.LineTo(new Vector2(ox + s * 0.38f, oy + s * 0.92f));
                    p.LineTo(new Vector2(ox + s * 0.78f, oy + s * 0.44f));
                    p.LineTo(new Vector2(ox + s * 0.52f, oy + s * 0.44f));
                    p.ClosePath();
                    p.Fill();
                    break;
                }
                case DtIconType.Alert:
                {
                    p.fillColor = new Color(0.95f, 0.68f, 0.16f, 1f);
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.50f, oy + s * 0.12f));
                    p.LineTo(new Vector2(ox + s * 0.90f, oy + s * 0.86f));
                    p.LineTo(new Vector2(ox + s * 0.10f, oy + s * 0.86f));
                    p.ClosePath();
                    p.Fill();

                    p.strokeColor = new Color(0.14f, 0.18f, 0.23f, 1f);
                    p.lineWidth = s * 0.10f;
                    p.lineCap = LineCap.Round;
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.50f, oy + s * 0.38f));
                    p.LineTo(new Vector2(ox + s * 0.50f, oy + s * 0.62f));
                    p.Stroke();

                    p.fillColor = new Color(0.14f, 0.18f, 0.23f, 1f);
                    p.BeginPath();
                    p.Arc(new Vector2(ox + s * 0.50f, oy + s * 0.74f), s * 0.055f, 0f, 360f);
                    p.Fill();
                    break;
                }
                case DtIconType.Close:
                {
                    p.strokeColor = new Color(0.68f, 0.75f, 0.84f, 1f);
                    p.lineWidth = Mathf.Max(1.6f, s * 0.14f);
                    p.lineCap = LineCap.Round;
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.2f, oy + s * 0.2f));
                    p.LineTo(new Vector2(ox + s * 0.8f, oy + s * 0.8f));
                    p.MoveTo(new Vector2(ox + s * 0.8f, oy + s * 0.2f));
                    p.LineTo(new Vector2(ox + s * 0.2f, oy + s * 0.8f));
                    p.Stroke();
                    break;
                }
                case DtIconType.Robot:
                {
                    Color col = new Color(0.76f, 0.82f, 0.89f, 1f);
                    p.strokeColor = col;
                    p.lineWidth = s * 0.11f;
                    p.lineCap = LineCap.Round;
                    p.lineJoin = LineJoin.Round;
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.20f, oy + s * 0.88f));
                    p.LineTo(new Vector2(ox + s * 0.66f, oy + s * 0.88f));
                    p.MoveTo(new Vector2(ox + s * 0.38f, oy + s * 0.88f));
                    p.LineTo(new Vector2(ox + s * 0.32f, oy + s * 0.52f));
                    p.LineTo(new Vector2(ox + s * 0.58f, oy + s * 0.22f));
                    p.LineTo(new Vector2(ox + s * 0.78f, oy + s * 0.36f));
                    p.Stroke();
                    p.fillColor = col;
                    p.BeginPath();
                    p.Arc(new Vector2(ox + s * 0.58f, oy + s * 0.22f), s * 0.08f, 0f, 360f);
                    p.Fill();
                    break;
                }
                case DtIconType.Machine:
                {
                    Color col = new Color(0.70f, 0.78f, 0.87f, 1f);
                    p.fillColor = col;
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.14f, oy + s * 0.32f));
                    p.LineTo(new Vector2(ox + s * 0.86f, oy + s * 0.32f));
                    p.LineTo(new Vector2(ox + s * 0.86f, oy + s * 0.80f));
                    p.LineTo(new Vector2(ox + s * 0.14f, oy + s * 0.80f));
                    p.ClosePath();
                    p.Fill();
                    p.fillColor = new Color(0.20f, 0.25f, 0.31f, 1f);
                    p.BeginPath();
                    p.Arc(new Vector2(ox + s * 0.34f, oy + s * 0.56f), s * 0.07f, 0f, 360f);
                    p.Arc(new Vector2(ox + s * 0.54f, oy + s * 0.56f), s * 0.07f, 0f, 360f);
                    p.Fill();
                    break;
                }
                case DtIconType.PlayBadge:
                {
                    p.fillColor = new Color(0.24f, 0.82f, 0.40f, 1f);
                    p.BeginPath();
                    p.Arc(new Vector2(ox + s * 0.5f, oy + s * 0.5f), s * 0.44f, 0f, 360f);
                    p.Fill();
                    p.fillColor = new Color(0.08f, 0.12f, 0.16f, 1f);
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.40f, oy + s * 0.30f));
                    p.LineTo(new Vector2(ox + s * 0.72f, oy + s * 0.50f));
                    p.LineTo(new Vector2(ox + s * 0.40f, oy + s * 0.70f));
                    p.ClosePath();
                    p.Fill();
                    break;
                }
                case DtIconType.PauseBadge:
                {
                    p.fillColor = new Color(0.95f, 0.68f, 0.14f, 1f);
                    p.BeginPath();
                    p.Arc(new Vector2(ox + s * 0.5f, oy + s * 0.5f), s * 0.44f, 0f, 360f);
                    p.Fill();
                    p.strokeColor = new Color(0.08f, 0.12f, 0.16f, 1f);
                    p.lineWidth = s * 0.12f;
                    p.lineCap = LineCap.Round;
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.40f, oy + s * 0.33f));
                    p.LineTo(new Vector2(ox + s * 0.40f, oy + s * 0.67f));
                    p.MoveTo(new Vector2(ox + s * 0.60f, oy + s * 0.33f));
                    p.LineTo(new Vector2(ox + s * 0.60f, oy + s * 0.67f));
                    p.Stroke();
                    break;
                }
                case DtIconType.FaultBadge:
                {
                    p.fillColor = new Color(0.92f, 0.28f, 0.28f, 1f);
                    p.BeginPath();
                    p.Arc(new Vector2(ox + s * 0.5f, oy + s * 0.5f), s * 0.44f, 0f, 360f);
                    p.Fill();
                    p.strokeColor = new Color(0.08f, 0.12f, 0.16f, 1f);
                    p.lineWidth = s * 0.12f;
                    p.lineCap = LineCap.Round;
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.50f, oy + s * 0.30f));
                    p.LineTo(new Vector2(ox + s * 0.50f, oy + s * 0.54f));
                    p.Stroke();
                    p.fillColor = new Color(0.08f, 0.12f, 0.16f, 1f);
                    p.BeginPath();
                    p.Arc(new Vector2(ox + s * 0.50f, oy + s * 0.68f), s * 0.065f, 0f, 360f);
                    p.Fill();
                    break;
                }
                case DtIconType.Cube:
                {
                    p.strokeColor = new Color(0.36f, 0.68f, 0.96f, 1f);
                    p.lineWidth = Mathf.Max(1.6f, s * 0.08f);
                    p.lineJoin = LineJoin.Round;
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.50f, oy + s * 0.12f));
                    p.LineTo(new Vector2(ox + s * 0.84f, oy + s * 0.30f));
                    p.LineTo(new Vector2(ox + s * 0.84f, oy + s * 0.70f));
                    p.LineTo(new Vector2(ox + s * 0.50f, oy + s * 0.88f));
                    p.LineTo(new Vector2(ox + s * 0.16f, oy + s * 0.70f));
                    p.LineTo(new Vector2(ox + s * 0.16f, oy + s * 0.30f));
                    p.ClosePath();
                    p.MoveTo(new Vector2(ox + s * 0.16f, oy + s * 0.30f));
                    p.LineTo(new Vector2(ox + s * 0.50f, oy + s * 0.48f));
                    p.LineTo(new Vector2(ox + s * 0.84f, oy + s * 0.30f));
                    p.MoveTo(new Vector2(ox + s * 0.50f, oy + s * 0.48f));
                    p.LineTo(new Vector2(ox + s * 0.50f, oy + s * 0.88f));
                    p.Stroke();
                    break;
                }
                case DtIconType.Thermometer:
                {
                    Color col = new Color(0.18f, 0.82f, 0.78f, 1f);
                    p.strokeColor = col;
                    p.lineWidth = Mathf.Max(1.6f, s * 0.10f);
                    p.lineCap = LineCap.Round;
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.50f, oy + s * 0.16f));
                    p.LineTo(new Vector2(ox + s * 0.50f, oy + s * 0.66f));
                    p.Stroke();
                    p.fillColor = col;
                    p.BeginPath();
                    p.Arc(new Vector2(ox + s * 0.50f, oy + s * 0.74f), s * 0.16f, 0f, 360f);
                    p.Fill();
                    break;
                }
                case DtIconType.Pulse:
                {
                    p.strokeColor = new Color(0.18f, 0.82f, 0.78f, 1f);
                    p.lineWidth = Mathf.Max(1.6f, s * 0.10f);
                    p.lineCap = LineCap.Round;
                    p.lineJoin = LineJoin.Round;
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.10f, oy + s * 0.54f));
                    p.LineTo(new Vector2(ox + s * 0.28f, oy + s * 0.54f));
                    p.LineTo(new Vector2(ox + s * 0.40f, oy + s * 0.24f));
                    p.LineTo(new Vector2(ox + s * 0.56f, oy + s * 0.80f));
                    p.LineTo(new Vector2(ox + s * 0.70f, oy + s * 0.42f));
                    p.LineTo(new Vector2(ox + s * 0.90f, oy + s * 0.54f));
                    p.Stroke();
                    break;
                }
                case DtIconType.BarChart:
                {
                    p.fillColor = new Color(0.45f, 0.72f, 0.96f, 1f);
                    float bw = s * 0.18f;
                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.14f, oy + s * 0.86f));
                    p.LineTo(new Vector2(ox + s * 0.14f, oy + s * 0.54f));
                    p.LineTo(new Vector2(ox + s * 0.14f + bw, oy + s * 0.54f));
                    p.LineTo(new Vector2(ox + s * 0.14f + bw, oy + s * 0.86f));
                    p.ClosePath();
                    p.Fill();

                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.41f, oy + s * 0.86f));
                    p.LineTo(new Vector2(ox + s * 0.41f, oy + s * 0.34f));
                    p.LineTo(new Vector2(ox + s * 0.41f + bw, oy + s * 0.34f));
                    p.LineTo(new Vector2(ox + s * 0.41f + bw, oy + s * 0.86f));
                    p.ClosePath();
                    p.Fill();

                    p.BeginPath();
                    p.MoveTo(new Vector2(ox + s * 0.68f, oy + s * 0.86f));
                    p.LineTo(new Vector2(ox + s * 0.68f, oy + s * 0.16f));
                    p.LineTo(new Vector2(ox + s * 0.68f + bw, oy + s * 0.16f));
                    p.LineTo(new Vector2(ox + s * 0.68f + bw, oy + s * 0.86f));
                    p.ClosePath();
                    p.Fill();
                    break;
                }
                case DtIconType.Weather:
                {
                    p.fillColor = new Color(0.96f, 0.76f, 0.24f, 1f);
                    p.BeginPath();
                    p.Arc(new Vector2(ox + s * 0.38f, oy + s * 0.42f), s * 0.22f, 0f, 360f);
                    p.Fill();

                    p.fillColor = new Color(0.75f, 0.87f, 0.98f, 1f);
                    p.BeginPath();
                    p.Arc(new Vector2(ox + s * 0.48f, oy + s * 0.58f), s * 0.20f, 0f, 360f);
                    p.Arc(new Vector2(ox + s * 0.68f, oy + s * 0.62f), s * 0.16f, 0f, 360f);
                    p.Arc(new Vector2(ox + s * 0.32f, oy + s * 0.64f), s * 0.14f, 0f, 360f);
                    p.Fill();
                    break;
                }
            }
        }
    }

    [UxmlElement]
    public partial class DtDonutChartElement : VisualElement
    {
        private readonly List<float> _values = new List<float> { 16f, 2f, 2f, 2f };
        private readonly List<Color> _colors = new List<Color>
        {
            new Color(0.23f, 0.82f, 0.39f, 1f),
            new Color(0.96f, 0.68f, 0.12f, 1f),
            new Color(0.92f, 0.29f, 0.29f, 1f),
            new Color(0.58f, 0.61f, 0.66f, 1f)
        };

        public DtDonutChartElement()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += OnGenerateVisualContent;
        }

        public void SetData(IReadOnlyList<float> values, IReadOnlyList<Color> colors)
        {
            _values.Clear();
            _colors.Clear();
            if (values != null) _values.AddRange(values);
            if (colors != null) _colors.AddRange(colors);
            MarkDirtyRepaint();
        }

        private void OnGenerateVisualContent(MeshGenerationContext ctx)
        {
            Rect r = contentRect;
            if (r.width < 4f || r.height < 4f || _values.Count == 0) return;

            float total = 0f;
            for (int i = 0; i < _values.Count; i++) total += Mathf.Max(0f, _values[i]);
            if (total <= 0.0001f) return;

            var p = ctx.painter2D;
            Vector2 center = r.center;
            float ringThickness = Mathf.Min(r.width, r.height) * 0.15f;
            float radius = Mathf.Min(r.width, r.height) * 0.5f - ringThickness * 0.6f;

            p.lineWidth = ringThickness;
            p.lineCap = LineCap.Butt;

            float angleDeg = -90f;
            for (int i = 0; i < _values.Count; i++)
            {
                float frac = Mathf.Max(0f, _values[i]) / total;
                if (frac <= 0f) continue;

                float sweepDeg = frac * 360f;
                p.strokeColor = i < _colors.Count ? _colors[i] : Color.white;
                p.BeginPath();
                p.Arc(center, radius, angleDeg, angleDeg + sweepDeg);
                p.Stroke();
                angleDeg += sweepDeg;
            }
        }
    }

    [UxmlElement]
    public partial class DtBarChartElement : VisualElement
    {
        private readonly List<float> _values = new List<float> { 900f, 620f, 500f, 350f };
        private readonly List<string> _labels = new List<string> { "Assembly", "Packaging", "Inspection", "Storage" };
        private readonly List<Label> _yLabels = new List<Label>();
        private readonly List<Label> _xLabels = new List<Label>();

        private const float LeftPad = 38f;
        private const float RightPad = 8f;
        private const float TopPad = 6f;
        private const float BottomPad = 20f;
        private const float MaxAxis = 1000f;

        public DtBarChartElement()
        {
            pickingMode = PickingMode.Ignore;
            BuildAxisLabels();
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<GeometryChangedEvent>(_ => PositionAxisLabels());
        }

        public void SetData(IReadOnlyList<float> values, IReadOnlyList<string> labels)
        {
            _values.Clear();
            if (values != null) _values.AddRange(values);
            if (labels != null && labels.Count == _xLabels.Count)
            {
                _labels.Clear();
                _labels.AddRange(labels);
                for (int i = 0; i < _xLabels.Count; i++) _xLabels[i].text = _labels[i];
            }
            MarkDirtyRepaint();
        }

        private void BuildAxisLabels()
        {
            string[] yTexts = { "1,000", "750", "500", "250", "0" };
            for (int i = 0; i < yTexts.Length; i++)
            {
                var lbl = new Label(yTexts[i]);
                lbl.style.position = Position.Absolute;
                lbl.style.fontSize = 10;
                lbl.style.color = new Color(0.70f, 0.76f, 0.84f, 1f);
                lbl.style.unityTextAlign = TextAnchor.MiddleRight;
                lbl.style.width = 34;
                Add(lbl);
                _yLabels.Add(lbl);
            }

            for (int i = 0; i < _labels.Count; i++)
            {
                var lbl = new Label(_labels[i]);
                lbl.style.position = Position.Absolute;
                lbl.style.fontSize = 10;
                lbl.style.color = new Color(0.78f, 0.84f, 0.90f, 1f);
                lbl.style.unityTextAlign = TextAnchor.UpperCenter;
                Add(lbl);
                _xLabels.Add(lbl);
            }
        }

        private void PositionAxisLabels()
        {
            Rect r = contentRect;
            if (r.width < 60f || r.height < 40f) return;

            float plotH = r.height - TopPad - BottomPad;
            float plotW = r.width - LeftPad - RightPad;

            for (int i = 0; i < _yLabels.Count; i++)
            {
                float t = i / (float)(_yLabels.Count - 1);
                float y = TopPad + t * plotH - 7f;
                _yLabels[i].style.left = 0;
                _yLabels[i].style.top = y;
            }

            float slotW = plotW / Mathf.Max(1, _xLabels.Count);
            for (int i = 0; i < _xLabels.Count; i++)
            {
                _xLabels[i].style.left = LeftPad + i * slotW;
                _xLabels[i].style.width = slotW;
                _xLabels[i].style.top = r.height - BottomPad + 4f;
            }
        }

        private void OnGenerateVisualContent(MeshGenerationContext ctx)
        {
            Rect r = contentRect;
            if (r.width < 60f || r.height < 40f || _values.Count == 0) return;

            var p = ctx.painter2D;
            float x0 = r.x + LeftPad;
            float y0 = r.y + TopPad;
            float plotW = r.width - LeftPad - RightPad;
            float plotH = r.height - TopPad - BottomPad;
            float yBottom = y0 + plotH;

            // Gridlines
            p.strokeColor = new Color(0.55f, 0.64f, 0.75f, 0.20f);
            p.lineWidth = 1f;
            for (int i = 0; i <= 4; i++)
            {
                float gy = y0 + (i / 4f) * plotH;
                p.BeginPath();
                p.MoveTo(new Vector2(x0, gy));
                p.LineTo(new Vector2(x0 + plotW, gy));
                p.Stroke();
            }

            // Baseline
            p.strokeColor = new Color(0.65f, 0.73f, 0.83f, 0.45f);
            p.BeginPath();
            p.MoveTo(new Vector2(x0, yBottom));
            p.LineTo(new Vector2(x0 + plotW, yBottom));
            p.Stroke();

            // Bars
            int count = _values.Count;
            float slotW = plotW / count;
            float barW = slotW * 0.52f;
            float maxVal = MaxAxis;
            for (int i = 0; i < count; i++)
            {
                if (_values[i] > maxVal) maxVal = _values[i];
            }

            for (int i = 0; i < count; i++)
            {
                float norm = Mathf.Clamp01(_values[i] / maxVal);
                float bh = Mathf.Max(4f, norm * plotH);
                float bx = x0 + i * slotW + (slotW - barW) * 0.5f;
                float by = yBottom - bh;

                p.fillColor = new Color(0.22f, 0.62f, 0.96f, 1f);
                p.BeginPath();
                p.MoveTo(new Vector2(bx, yBottom));
                p.LineTo(new Vector2(bx, by + 3f));
                p.LineTo(new Vector2(bx + 3f, by));
                p.LineTo(new Vector2(bx + barW - 3f, by));
                p.LineTo(new Vector2(bx + barW, by + 3f));
                p.LineTo(new Vector2(bx + barW, yBottom));
                p.ClosePath();
                p.Fill();

                // Top highlight
                p.fillColor = new Color(0.50f, 0.80f, 1f, 0.65f);
                p.BeginPath();
                p.MoveTo(new Vector2(bx + 2f, by));
                p.LineTo(new Vector2(bx + barW - 2f, by));
                p.LineTo(new Vector2(bx + barW - 2f, by + 2.5f));
                p.LineTo(new Vector2(bx + 2f, by + 2.5f));
                p.ClosePath();
                p.Fill();
            }
        }
    }

    [UxmlElement]
    public partial class DtSparklineElement : VisualElement
    {
        private readonly List<float> _values = new List<float> { 610f, 760f, 830f, 910f, 975f, 1060f, 1150f };

        public DtSparklineElement()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += OnGenerateVisualContent;
        }

        public void SetData(IReadOnlyList<float> values)
        {
            _values.Clear();
            if (values != null) _values.AddRange(values);
            MarkDirtyRepaint();
        }

        private void OnGenerateVisualContent(MeshGenerationContext ctx)
        {
            Rect r = contentRect;
            if (r.width < 10f || r.height < 6f || _values.Count < 2) return;

            float min = float.MaxValue, max = float.MinValue;
            for (int i = 0; i < _values.Count; i++)
            {
                if (_values[i] < min) min = _values[i];
                if (_values[i] > max) max = _values[i];
            }
            float range = Mathf.Max(1f, max - min);
            min -= range * 0.15f;
            max += range * 0.15f;
            range = max - min;

            var pts = new Vector2[_values.Count];
            for (int i = 0; i < _values.Count; i++)
            {
                float nx = i / (float)(_values.Count - 1);
                float ny = (_values[i] - min) / range;
                pts[i] = new Vector2(r.x + nx * r.width, r.y + r.height - ny * r.height);
            }

            var p = ctx.painter2D;
            p.fillColor = new Color(0.22f, 0.58f, 0.94f, 0.24f);
            p.BeginPath();
            p.MoveTo(new Vector2(pts[0].x, r.yMax));
            for (int i = 0; i < pts.Length; i++) p.LineTo(pts[i]);
            p.LineTo(new Vector2(pts[pts.Length - 1].x, r.yMax));
            p.ClosePath();
            p.Fill();

            p.strokeColor = new Color(0.28f, 0.68f, 0.98f, 1f);
            p.lineWidth = 2.4f;
            p.lineCap = LineCap.Round;
            p.lineJoin = LineJoin.Round;
            p.BeginPath();
            p.MoveTo(pts[0]);
            for (int i = 1; i < pts.Length; i++) p.LineTo(pts[i]);
            p.Stroke();
        }
    }

    [UxmlElement]
    public partial class DtAreaChartElement : VisualElement
    {
        private readonly List<float> _values = new List<float> { 610f, 760f, 830f, 910f, 975f, 1060f, 1150f };
        private readonly List<string> _xTexts = new List<string> { "11:00", "11:10", "11:20", "11:30", "11:40", "11:50", "12:00" };
        private readonly List<Label> _yLabels = new List<Label>();
        private readonly List<Label> _xLabels = new List<Label>();
        private float _maxAxis = 1250f;

        private const float LeftPad = 38f;
        private const float RightPad = 10f;
        private const float TopPad = 8f;
        private const float BottomPad = 20f;

        public DtAreaChartElement()
        {
            pickingMode = PickingMode.Ignore;
            BuildAxisLabels();
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<GeometryChangedEvent>(_ => PositionAxisLabels());
        }

        public void SetData(IReadOnlyList<float> values, IReadOnlyList<string> labels, float maxAxis = 1250f)
        {
            _values.Clear();
            if (values != null) _values.AddRange(values);
            _maxAxis = Mathf.Max(10f, maxAxis);
            for (int i = 0; i < _yLabels.Count; i++)
            {
                float v = _maxAxis * (1f - i / 5f);
                _yLabels[i].text = v >= 1000f ? $"{v:N0}" : $"{v:0}";
            }
            if (labels != null && labels.Count == _xLabels.Count)
            {
                _xTexts.Clear();
                _xTexts.AddRange(labels);
                for (int i = 0; i < _xLabels.Count; i++) _xLabels[i].text = _xTexts[i];
            }
            MarkDirtyRepaint();
        }

        private void BuildAxisLabels()
        {
            string[] yTexts = { "1,250", "1,000", "750", "500", "250", "0" };
            for (int i = 0; i < yTexts.Length; i++)
            {
                var lbl = new Label(yTexts[i]);
                lbl.style.position = Position.Absolute;
                lbl.style.fontSize = 10;
                lbl.style.color = new Color(0.70f, 0.76f, 0.84f, 1f);
                lbl.style.unityTextAlign = TextAnchor.MiddleRight;
                lbl.style.width = 34;
                Add(lbl);
                _yLabels.Add(lbl);
            }

            for (int i = 0; i < _xTexts.Count; i++)
            {
                var lbl = new Label(_xTexts[i]);
                lbl.style.position = Position.Absolute;
                lbl.style.fontSize = 9.5f;
                lbl.style.color = new Color(0.72f, 0.79f, 0.87f, 1f);
                lbl.style.unityTextAlign = TextAnchor.UpperCenter;
                Add(lbl);
                _xLabels.Add(lbl);
            }
        }

        private void PositionAxisLabels()
        {
            Rect r = contentRect;
            if (r.width < 60f || r.height < 40f) return;

            float plotH = r.height - TopPad - BottomPad;
            float plotW = r.width - LeftPad - RightPad;

            for (int i = 0; i < _yLabels.Count; i++)
            {
                float t = i / (float)(_yLabels.Count - 1);
                _yLabels[i].style.left = 0;
                _yLabels[i].style.top = TopPad + t * plotH - 7f;
            }

            for (int i = 0; i < _xLabels.Count; i++)
            {
                float t = _xLabels.Count > 1 ? i / (float)(_xLabels.Count - 1) : 0f;
                _xLabels[i].style.width = 38;
                _xLabels[i].style.left = LeftPad + t * plotW - 19f;
                _xLabels[i].style.top = r.height - BottomPad + 4f;
            }
        }

        private void OnGenerateVisualContent(MeshGenerationContext ctx)
        {
            Rect r = contentRect;
            if (r.width < 60f || r.height < 40f || _values.Count < 2) return;

            var p = ctx.painter2D;
            float x0 = r.x + LeftPad;
            float y0 = r.y + TopPad;
            float plotW = r.width - LeftPad - RightPad;
            float plotH = r.height - TopPad - BottomPad;
            float yBottom = y0 + plotH;

            // Horizontal & vertical gridlines
            p.strokeColor = new Color(0.55f, 0.64f, 0.75f, 0.20f);
            p.lineWidth = 1f;
            for (int i = 0; i <= 5; i++)
            {
                float gy = y0 + (i / 5f) * plotH;
                p.BeginPath();
                p.MoveTo(new Vector2(x0, gy));
                p.LineTo(new Vector2(x0 + plotW, gy));
                p.Stroke();
            }
            for (int i = 0; i < _values.Count; i++)
            {
                float gx = x0 + (i / (float)(_values.Count - 1)) * plotW;
                p.BeginPath();
                p.MoveTo(new Vector2(gx, y0));
                p.LineTo(new Vector2(gx, yBottom));
                p.Stroke();
            }

            // Compute data points
            var pts = new Vector2[_values.Count];
            for (int i = 0; i < _values.Count; i++)
            {
                float nx = i / (float)(_values.Count - 1);
                float ny = Mathf.Clamp01(_values[i] / _maxAxis);
                pts[i] = new Vector2(x0 + nx * plotW, yBottom - ny * plotH);
            }

            // Translucent area fill
            p.fillColor = new Color(0.18f, 0.56f, 0.88f, 0.28f);
            p.BeginPath();
            p.MoveTo(new Vector2(pts[0].x, yBottom));
            for (int i = 0; i < pts.Length; i++) p.LineTo(pts[i]);
            p.LineTo(new Vector2(pts[pts.Length - 1].x, yBottom));
            p.ClosePath();
            p.Fill();

            // Crisp line
            p.strokeColor = new Color(0.28f, 0.70f, 1f, 1f);
            p.lineWidth = 2.6f;
            p.lineCap = LineCap.Round;
            p.lineJoin = LineJoin.Round;
            p.BeginPath();
            p.MoveTo(pts[0]);
            for (int i = 1; i < pts.Length; i++) p.LineTo(pts[i]);
            p.Stroke();

            // Glowing white-centered data points
            for (int i = 0; i < pts.Length; i++)
            {
                p.fillColor = new Color(0.28f, 0.70f, 1f, 0.45f);
                p.BeginPath();
                p.Arc(pts[i], 5.5f, 0f, 360f);
                p.Fill();

                p.fillColor = Color.white;
                p.BeginPath();
                p.Arc(pts[i], 3.0f, 0f, 360f);
                p.Fill();
            }
        }
    }
}
