using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace Wdi
{
    /// First-person walking, leaning into stations, and one pointer for mouse, touch and gamepad.
    public class Player : MonoBehaviour
    {
        public Camera Cam; public Station Station { get; private set; }
        CharacterController cc; float yaw, pitch, vy, bob, stepAt; Hot hover; Vector3 hoverAt;
        Vector3 fromP; Quaternion fromR; float blend = 1; float fov = 66, fromFov;
        public bool Frozen; public Vector2 Stick; public bool IsTouch { get; private set; }
        int stickId = -1, lookId = -1; Vector2 stickStart, lookStart, lookLast; float lookT; bool lookMoved; Vector2 pad; bool usePad;
        Vector2 dragLast, dragStart; bool dragging, dragMoved;
        const float Eye = 1.58f;
        public Hot Hover => hover;

        public void Init()
        {
            cc = gameObject.AddComponent<CharacterController>(); cc.radius = .24f; cc.height = 1.7f; cc.center = new Vector3(0, .87f, 0); cc.stepOffset = .25f; cc.skinWidth = .03f;
            EnhancedTouchSupport.Enable(); IsTouch = Application.isMobilePlatform || Bot.Touch;
        }
        public void Teleport(Vector3 p, float y) { cc.enabled = false; transform.position = p; cc.enabled = true; yaw = y; pitch = 4; Station = null; blend = 1; SetHover(null); }
        public void Look(float y, float p) { yaw = y; pitch = p; }
        public float Yaw => yaw;

        public void Focus(Station s)
        {
            if (Station == s) return; if (Station == null) { fromP = Cam.transform.position; fromR = Cam.transform.rotation; fromFov = Cam.fieldOfView; } else { fromP = Cam.transform.position; fromR = Cam.transform.rotation; fromFov = Cam.fieldOfView; }
            Station?.exit?.Invoke(); Station = s; blend = 0; SetHover(null); Unlock(); s.enter?.Invoke(); Audio.Play("focus"); Game.I.Hud.OnFocus(s);
        }
        public void Unfocus()
        {
            if (Station == null) return; fromP = Cam.transform.position; fromR = Cam.transform.rotation; fromFov = Cam.fieldOfView; var s = Station; Station = null; blend = 0; s.exit?.Invoke(); SetHover(null); Game.I.Hud.OnFocus(null); Lock();
        }

        // ---- cursor
        public bool Locked => UnityEngine.Cursor.lockState == CursorLockMode.Locked;
        public void Lock() { if (IsTouch || Save.D.dragLook || Bot.Active || Station != null || Frozen || usePad) return; Want(1); UnityEngine.Cursor.lockState = CursorLockMode.Locked; UnityEngine.Cursor.visible = false; lockT = 0; }
        float lockT;
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void WdiMouse(int want); static void Want(int w) => WdiMouse(w);
#else
        static void Want(int w) { }
#endif
        public void Unlock() { Want(0); UnityEngine.Cursor.lockState = CursorLockMode.None; UnityEngine.Cursor.visible = !usePad; }

        void Update()
        {
            if (Game.I.Room == null) return;
            float dt = Mathf.Min(Time.deltaTime, .05f); Vector2 move = Vector2.zero, look = Vector2.zero; bool click = false; Vector2 point = new Vector2(Screen.width, Screen.height) * .5f; bool hasPoint = Locked;
            var kb = Keyboard.current; var ms = Mouse.current; var gp = Gamepad.current;
            if (!Frozen)
            {
                if (kb != null)
                {
                    if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y++; if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y--; if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x--; if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x++;
                }
                if (Touch.activeTouches.Count > 0) { IsTouch = true; Touches(ref look, ref click, ref point, ref hasPoint); }
                else if (ms != null && (!IsTouch || ms.delta.ReadValue().sqrMagnitude > 0 || ms.leftButton.wasPressedThisFrame))
                {
                    var mp = ms.position.ReadValue(); bool ui = Game.I.Hud.Over(mp); if (ms.delta.ReadValue().sqrMagnitude > 0) usePad = false;
                    if (Locked) { lockT += Time.unscaledDeltaTime; if (lockT > .12f) look += Vector2.ClampMagnitude(ms.delta.ReadValue(), 400) * .075f; if (ms.leftButton.wasPressedThisFrame) click = true; }
                    else if (Station != null) { point = mp; hasPoint = !ui; click = ms.leftButton.wasPressedThisFrame && !ui; if (ms.rightButton.wasPressedThisFrame) { Unfocus(); return; } }
                    else
                    {   // unlocked: drag to look, click to use, click on nothing to take the mouse
                        point = mp; hasPoint = !ui;
                        if (ms.leftButton.wasPressedThisFrame && !ui) { dragging = true; dragMoved = false; dragStart = dragLast = mp; }
                        if (dragging && ms.leftButton.isPressed) { if ((mp - dragStart).magnitude > 8) dragMoved = true; if (dragMoved) look += (dragLast - mp) * .12f; dragLast = mp; }
                        if (dragging && ms.leftButton.wasReleasedThisFrame) { dragging = false; if (!dragMoved) { if (hover) click = true; else Lock(); } }
                    }
                }
                if (gp != null)
                {
                    var l = gp.leftStick.ReadValue(); var r = gp.rightStick.ReadValue(); if (l.magnitude > .2f || r.magnitude > .2f || gp.buttonSouth.wasPressedThisFrame) usePad = true;
                    if (usePad)
                    {
                        if (Station == null) { if (l.magnitude > .15f) move += l; if (r.magnitude > .12f) look += r * r.magnitude * 150 * dt; }
                        else { if (pad == Vector2.zero) pad = point; pad += (l + r) * (Screen.height * .75f * dt); pad = new Vector2(Mathf.Clamp(pad.x, 0, Screen.width), Mathf.Clamp(pad.y, 0, Screen.height)); point = pad; }
                        hasPoint = true; if (gp.buttonSouth.wasPressedThisFrame) click = true; if (gp.buttonEast.wasPressedThisFrame && Station != null) { Unfocus(); return; }
                        if (gp.buttonNorth.wasPressedThisFrame) Game.I.Hud.ToggleHints(); if (gp.buttonWest.wasPressedThisFrame) Game.I.Hud.ToggleNotes();
                    }
                }
                if (kb != null)
                {
                    if (kb.eKey.wasPressedThisFrame || (kb.fKey.wasPressedThisFrame)) click = true;
                    if (Station != null && (kb.qKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame)) { Unfocus(); return; }
                }
            }
            Game.I.Hud.PadCursor(usePad && Station != null ? point : (Vector2?)null);

            if (Station == null)
            {
                float k = Save.D.sens; yaw += look.x * k; pitch = Mathf.Clamp(pitch - look.y * k * (Save.D.invertY ? -1 : 1), -78, 78);
                move += Stick; if (move.sqrMagnitude > 1) move.Normalize();
                bool run = kb != null && kb.leftShiftKey.isPressed; var v = Quaternion.Euler(0, yaw, 0) * new Vector3(move.x, 0, move.y) * (run ? 3.9f : 2.6f); v += Walk(dt);
                vy = cc.isGrounded ? -1 : vy - 12 * dt; if (cc.enabled) cc.Move((v + Vector3.up * vy) * dt); if (transform.position.y < -4) Teleport(Game.I.Room.Spawn, Game.I.Room.SpawnYaw);
                float sp = new Vector2(cc.velocity.x, cc.velocity.z).magnitude; bob += sp * dt * 3.1f; if (sp > .5f && bob - stepAt > Mathf.PI) { stepAt = bob; Audio.Play("step_" + Game.I.Room.StepKind, .35f, UnityEngine.Random.Range(.9f, 1.1f)); }
                float b = Save.D.reduceMotion ? 0 : Mathf.Sin(bob * 2) * .014f * Mathf.Clamp01(sp);
                Place(transform.position + Vector3.up * (Eye + b), Quaternion.Euler(pitch, yaw, 0), fov * (Cam.aspect < 1.4f ? 1.1f : 1), dt);
            }
            else
            {
                Station.Pose(Cam.aspect, Station.fov, out var p, out var r);
                if (!Save.D.reduceMotion && !Station.still && hasPoint && !IsTouch) { var n = new Vector2(point.x / Screen.width - .5f, point.y / Screen.height - .5f); r *= Quaternion.Euler(-n.y * 2.2f, n.x * 3f, 0); }
                Place(p, r, Station.fov, dt);
            }
            if (Frozen || blend < .6f) { SetHover(null); return; }
            Hot h = null; if (hasPoint || click) h = Pick(point, out hoverAt); SetHover(h);
            Game.I.Hud.Pointer(h, point, Locked);
            if (click) { if (h) { h.Click(hoverAt); if (IsTouch) Game.I.Hud.TapLabel(h); } else if (Station == null) Far(point); }
        }

        void Place(Vector3 p, Quaternion r, float f, float dt)
        {
            if (blend < 1) { blend = Mathf.Min(1, blend + dt * (Save.D.reduceMotion ? 8 : 2.6f)); float x = Tw.Smooth(blend); Cam.transform.SetPositionAndRotation(Vector3.Lerp(fromP, p, x), Quaternion.Slerp(fromR, r, x)); Cam.fieldOfView = Mathf.Lerp(fromFov, f, x); }
            else { Cam.transform.SetPositionAndRotation(p, r); Cam.fieldOfView = f; }
        }

        // tapping something across the room walks over to it; with a mouse you're just told
        Hot goal; float goalT, stuck; Vector3 goalAt;
        void Far(Vector2 point)
        {
            var h = PickRay(Cam.ScreenPointToRay(point), null, out var at, 12); if (!h) return;
            if (IsTouch) { goal = h; goalAt = at; goalT = 5; stuck = 0; } else Game.I.Hud.TooFar(point);
        }
        Vector3 Walk(float dt)
        {
            if (!goal) return Vector3.zero; if (Stick.sqrMagnitude > .01f || !goal.gameObject.activeInHierarchy || (goalT -= dt) < 0) { goal = null; return Vector3.zero; }
            var eye = transform.position + Vector3.up * Eye; var d = goalAt - eye; var flat = new Vector3(d.x, 0, d.z);
            if (PickRay(new Ray(eye, d.normalized), null, out var at, 2.5f) == goal) { var g = goal; goal = null; g.Click(at); Game.I.Hud.TapLabel(g); return Vector3.zero; }
            stuck = cc.velocity.magnitude < .3f ? stuck + dt : 0; if (stuck > .5f) { goal = null; Game.I.Hud.TooFar(Cam.WorldToScreenPoint(goalAt)); return Vector3.zero; }
            return flat.normalized * 2.8f;
        }

        void SetHover(Hot h) { if (h == hover) return; if (hover) hover.Glow(false); hover = h; if (h) { h.Glow(true); } }

        static readonly RaycastHit[] hits = new RaycastHit[48];
        public Hot Pick(Vector2 screen, out Vector3 at) => PickRay(Cam.ScreenPointToRay(screen), Station, out at);
        public static Hot PickRay(Ray ray, Station st, out Vector3 at, float range = 3.1f)
        {
            at = default; Hot best = null; float bd = 1e9f; int n = Physics.RaycastNonAlloc(ray, hits, st ? 14 : range, 1 << 6, QueryTriggerInteraction.Collide);
            for (int i = 0; i < n; i++)
            {
                var h = hits[i].collider.GetComponentInParent<Hot>(); if (!h || h.station != (h.isEntry ? h.station : st) || (h.isEntry && st != null)) continue;
                float d = hits[i].distance - h.prio; if (d < bd) { bd = d; best = h; at = hits[i].point; }
            }
            return best;
        }

        void Touches(ref Vector2 look, ref bool click, ref Vector2 point, ref bool hasPoint)
        {
            float scale = 800f / Mathf.Max(Screen.height, 1);
            foreach (var t in Touch.activeTouches)
            {
                var p = t.screenPosition;
                if (t.phase == UnityEngine.InputSystem.TouchPhase.Began)
                {
                    if (Game.I.Hud.Over(p)) continue;
                    if (Station == null && stickId < 0 && p.x < Screen.width * .38f && p.y < Screen.height * .62f) { stickId = t.touchId; stickStart = p; Game.I.Hud.StickAt(p, p); }
                    else if (lookId < 0) { lookId = t.touchId; lookStart = lookLast = p; lookT = Time.unscaledTime; lookMoved = false; }
                }
                bool end = t.phase == UnityEngine.InputSystem.TouchPhase.Ended || t.phase == UnityEngine.InputSystem.TouchPhase.Canceled;
                if (t.touchId == stickId)
                {
                    float rad = Screen.height * .11f; var d = Vector2.ClampMagnitude(p - stickStart, rad); Stick = d / rad; Game.I.Hud.StickAt(stickStart, stickStart + d);
                    if (end) { bool tap = (p - stickStart).magnitude < 12 / scale; stickId = -1; Stick = Vector2.zero; Game.I.Hud.StickAt(null, null); if (tap) { click = true; point = p; hasPoint = true; } }
                }
                else if (t.touchId == lookId)
                {
                    if ((p - lookStart).magnitude > 12 / scale) lookMoved = true; if (lookMoved && Station == null) look += (p - lookLast) * scale * .16f; lookLast = p;
                    if (end) { lookId = -1; if (!lookMoved && Time.unscaledTime - lookT < .6f) { click = true; point = p; hasPoint = true; } }
                }
            }
        }
        public void ReleaseTouches() { stickId = lookId = -1; Stick = Vector2.zero; Game.I.Hud.StickAt(null, null); }
    }
}
