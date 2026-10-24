using UnityEngine;

namespace Kopdes
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public Transform cam;
        public float walkSpeed = 4f, runSpeed = 6.5f, range = 3f;
        public int carryMax = 10;
        [HideInInspector] public int carried;
        [HideInInspector] public string prompt = "";

        CharacterController cc;
        float pitch, vy;

        void Awake() { cc = GetComponent<CharacterController>(); }
        void Start() { SetCursor(true); }

        static void SetCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        void Update()
        {
            if (GameInput.Escape()) SetCursor(Cursor.lockState != CursorLockMode.Locked);
            else if (GameInput.Click() && Cursor.lockState != CursorLockMode.Locked) SetCursor(true);

            prompt = "";
            var gm = GameManager.I;
            if (gm == null || gm.state != GameState.Playing || Cursor.lockState != CursorLockMode.Locked) return;

            // Kamera
            var look = GameInput.Look();
            transform.Rotate(0f, look.x, 0f);
            pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
            if (cam) cam.localEulerAngles = new Vector3(pitch, 0f, 0f);

            // Gerak
            var m = GameInput.Move();
            var dir = Vector3.ClampMagnitude(transform.right * m.x + transform.forward * m.y, 1f);
            float sp = GameInput.Sprint() ? runSpeed : walkSpeed;
            if (cc.isGrounded && vy < 0f) vy = -2f;
            vy -= 20f * Time.deltaTime;
            cc.Move((dir * sp + Vector3.up * vy) * Time.deltaTime);

            // Interaksi
            if (cam && Physics.Raycast(cam.position, cam.forward, out var hit, range, ~0, QueryTriggerInteraction.Ignore))
            {
                var it = hit.collider.GetComponentInParent<Interactable>();
                if (it != null)
                {
                    prompt = it.Prompt(this);
                    if (GameInput.Interact()) it.Interact(this);
                }
            }
        }
    }
}
