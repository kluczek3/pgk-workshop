using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Workshop
{
    [RequireComponent(typeof(Camera))]
    public class OrbitCamera : MonoBehaviour
    {
        public Vector3 Target = new Vector3(0f, 34f, 0f);
        public float Distance = 60f;
        public float Yaw = 35f;
        public float Pitch = 35f;
        public bool AutoRotate;
        public float Sensitivity = 0.1f;

        public static float PanelPixels;

        bool dragging;
        Vector2 lastPos;

        void Awake()
        {
            var cam = GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.25f, 0.50f, 0.90f);
        }

        void LateUpdate()
        {
            Vector2 pos = MousePosition();
            bool held = LeftHeld();

            if (held && !dragging && pos.x > PanelPixels) dragging = true;
            if (!held) dragging = false;

            if (dragging)
            {
                float k = Sensitivity * Distance / 60f;
                Yaw += (pos.x - lastPos.x) * k;
                Pitch = Mathf.Clamp(Pitch - (pos.y - lastPos.y) * k, -10f, 85f);
            }
            if (AutoRotate && !dragging) Yaw += 10f * Time.deltaTime;
            lastPos = pos;

            float scroll = Scroll();
            if (scroll != 0f) Distance = Mathf.Clamp(Distance - Mathf.Sign(scroll) * 3f, 20f, 150f);

            transform.position = Target + Quaternion.Euler(Pitch, Yaw, 0f) * new Vector3(0f, 0f, -Distance);
            transform.LookAt(Target);
        }

        public void ResetView()
        {
            Yaw = 35f; Pitch = 35f; Distance = 60f;
        }

#if ENABLE_INPUT_SYSTEM
        static Vector2 MousePosition() => Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
        static bool LeftHeld() => Mouse.current != null && Mouse.current.leftButton.isPressed;
        static float Scroll() => Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;
#else
        static Vector2 MousePosition() => Input.mousePosition;
        static bool LeftHeld() => Input.GetMouseButton(0);
        static float Scroll() => Input.mouseScrollDelta.y;
#endif
    }
}