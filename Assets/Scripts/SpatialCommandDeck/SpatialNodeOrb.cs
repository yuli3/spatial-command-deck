using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Oiyo.SpatialCommandDeck
{
    /// <summary>
    /// Interactive 3D volumetric node orb authored at build time for PICO SpatialAdapter GLB export,
    /// animated and interactive at runtime.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SpatialNodeOrb : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public WorkflowNodeItem Data { get; private set; }
        private Action<WorkflowNodeItem> _onSelected;
        private Vector3 _baseLocalPos;
        private Vector3 _baseScale;
        private float _phaseOffset;
        private float _pulseTimer;
        private bool _hovered;
        private bool _selected;

        public void BindRuntime(WorkflowNodeItem item, Action<WorkflowNodeItem> onSelected, float phaseOffset)
        {
            Data = item;
            _onSelected = onSelected;
            _baseLocalPos = transform.localPosition;
            _baseScale = transform.localScale;
            _phaseOffset = phaseOffset;
        }

        public void SetSelected(bool selected)
        {
            _selected = selected;
        }

        public void TriggerStatusUpdate(string newStatus)
        {
            if (Data != null) Data.status = newStatus;
            _pulseTimer = 1.2f;
        }

        private void Update()
        {
            if (_baseScale == Vector3.zero) return;
            float bob = Mathf.Sin(Time.time * 1.6f + _phaseOffset) * 0.014f;
            transform.localPosition = _baseLocalPos + new Vector3(0f, bob, 0f);
            transform.Rotate(Vector3.up, (_selected ? 45f : 18f) * Time.deltaTime, Space.Self);

            float pulseBoost = 0f;
            if (_pulseTimer > 0f)
            {
                _pulseTimer = Mathf.Max(0f, _pulseTimer - Time.deltaTime);
                pulseBoost = Mathf.Sin(_pulseTimer * Mathf.PI * 3f) * 0.25f;
            }
            float targetScale = (_selected ? 1.28f : (_hovered ? 1.15f : 1.0f)) + pulseBoost;
            transform.localScale = Vector3.Lerp(transform.localScale, _baseScale * targetScale, Time.deltaTime * 10f);
        }

        public void OnPointerClick(PointerEventData eventData) => _onSelected?.Invoke(Data);
        public void OnPointerEnter(PointerEventData eventData) => _hovered = true;
        public void OnPointerExit(PointerEventData eventData) => _hovered = false;
        private void OnMouseDown() => _onSelected?.Invoke(Data);
    }

    /// <summary>
    /// Animated glowing data-packet sphere traveling around the authored 3D workflow loop.
    /// </summary>
    public class WorkflowPacketPulse : MonoBehaviour
    {
        private Vector3[] _waypoints;
        private float _speed = 0.55f;
        private float _t;

        public void BindWaypoints(Vector3[] waypoints, float speed, float startOffset)
        {
            _waypoints = waypoints;
            _speed = speed;
            _t = startOffset;
        }

        private void Update()
        {
            if (_waypoints == null || _waypoints.Length < 2) return;
            _t = (_t + Time.deltaTime * _speed) % _waypoints.Length;
            int idx = Mathf.FloorToInt(_t);
            int next = (idx + 1) % _waypoints.Length;
            transform.localPosition = Vector3.Lerp(_waypoints[idx], _waypoints[next], _t - idx);
        }
    }
}
