using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Minigames
{
    public class CupMouseMover : MonoBehaviour
    {
        [Header("Límites horizontales en mundo")]
        public float minX = -5f;
        public float maxX = 5f;

        [Header("Control")]
        public bool canMove = false;   

        float _fixedY;
        Camera _cam;

        bool _isDragging = false;
        Vector3 _dragOffset;

        void Awake()
        {
            _cam = Camera.main;
        }

        void Start()
        {
            _fixedY = transform.position.y;
        }

        void Update()
        {
            if (!canMove) return;
            if (_cam == null || Pointer.current == null)
                return;

            var pointer = Pointer.current;

            if (pointer.press.wasPressedThisFrame)
            {
                StartDrag(pointer);
            }

            if (pointer.press.wasReleasedThisFrame)
            {
                _isDragging = false;
            }

            if (_isDragging)
            {
                DragUpdate(pointer);
            }
        }

        void StartDrag(Pointer pointer)
        {
            Vector2 screenPos = pointer.position.ReadValue();
            float zDist = -_cam.transform.position.z;

            Vector3 mouseWorld = _cam.ScreenToWorldPoint(
                new Vector3(screenPos.x, screenPos.y, zDist)
            );

            _isDragging = true;
            _dragOffset = transform.position - mouseWorld;
        }

        void DragUpdate(Pointer pointer)
        {
            Vector2 screenPos = pointer.position.ReadValue();
            float zDist = -_cam.transform.position.z;

            Vector3 mouseWorld = _cam.ScreenToWorldPoint(
                new Vector3(screenPos.x, screenPos.y, zDist)
            );

            Vector3 targetPos = mouseWorld + _dragOffset;
            float clampedX = Mathf.Clamp(targetPos.x, minX, maxX);

            transform.position = new Vector3(
                clampedX,
                _fixedY,
                transform.position.z
            );
        }
        public void EnableMovement(bool value)
        {
            canMove = value;
            if (!value)
                _isDragging = false;
        }
    }
}
