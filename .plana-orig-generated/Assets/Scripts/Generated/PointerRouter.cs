using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The one and only input path of this app.
///
/// The template EventSystem carries an input module bound to an actions asset this project
/// never ships a copy of, so nothing may depend on a uGUI pointer event arriving at all.
/// This component reads the pointer device of the Input System directly and hit-tests the
/// registered rects itself; every graphic is built with raycastTarget = false so the
/// EventSystem can never deliver a second, competing event.
///
/// Layers give modality for free: while a card is open its keys register on a higher layer
/// and everything underneath becomes unreachable - no blocking backdrop to remember, and no
/// "is a card open" flag for some path to forget to clear.
///
/// A rect registered with a DRAG handler answers two gestures with one registration: press
/// and release on itself is a tap and fires onClick, press on it and release on another
/// drag rect is a drag and calls the handler with the rect it landed on. That is what lets
/// the corkboard be strung by dragging pin to pin, exactly as the hint band says, while the
/// review capture - which can only tap - still reaches every control.
/// </summary>
public sealed class PointerRouter : MonoBehaviour
{
    private const float PressScale = 0.94f;

    // A rect this large is a backdrop or the whole playfield, not a key: scaling it under
    // the finger visibly squashes the screen.
    private const float FeedbackMaxWidthShare = 0.72f;
    private const float FeedbackMaxHeightShare = 0.4f;

    [SerializeField] private Canvas _canvas;

    private readonly List<RectTransform> _rects = new List<RectTransform>();
    private readonly List<Button> _buttons = new List<Button>();
    private readonly List<int> _layers = new List<int>();
    private readonly List<bool> _feedback = new List<bool>();
    private readonly List<System.Action<RectTransform>> _drops = new List<System.Action<RectTransform>>();

    private int _pressedIndex = -1;
    private bool _dragging;
    private Vector2 _dragPosition;

    public static PointerRouter Instance { get; private set; }

    /// <summary>How far from a drag target a release may land and still connect. Zero means
    /// an exact drop; the board raises it while LINK ASSIST is on.</summary>
    public float SnapRadius { get; set; }

    /// <summary>True while a press that started on a drag rect has not been released, so
    /// the board can draw a line from the held pin to the finger.</summary>
    public bool Dragging
    {
        get { return this._dragging; }
    }

    public RectTransform DragSource
    {
        get
        {
            if (!this._dragging || this._pressedIndex < 0 || this._pressedIndex >= this._rects.Count)
            {
                return null;
            }

            return this._rects[this._pressedIndex];
        }
    }

    public Vector2 DragPosition
    {
        get { return this._dragPosition; }
    }

    /// <summary>Where the pointer is right now, in screen pixels. A handler runs on the
    /// release, so this is the point the player lifted their finger at - which is what lets
    /// a whole playfield be ONE registered control whose handler works out what was under
    /// the tap, instead of a hit box per mark that would pick by draw order rather than by
    /// distance.</summary>
    public Vector2 PointerPosition
    {
        get { return this._dragPosition; }
    }

    /// <summary>The camera a screen point has to be read through, for callers that convert
    /// one themselves. Same branch as the hit test, for the same reason (C.98).</summary>
    public Camera CanvasCamera
    {
        get { return this.HitCamera(); }
    }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
        this.ReleaseAll();
    }

    private void Update()
    {
        this.PruneDead();
        this.TickPointer();
    }

    private void BindInstance()
    {
        Instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    /// <summary>
    /// The camera a screen point has to be interpreted through. An OVERLAY canvas wants a
    /// null camera and a ScreenSpace-Camera canvas wants the real one; pass the wrong one
    /// and RectangleContainsScreenPoint answers false for every rect on screen, which looks
    /// exactly like an app whose buttons were never wired - no error, no warning, just
    /// nothing happening anywhere (C.98).
    /// </summary>
    private Camera HitCamera()
    {
        if (this._canvas == null)
        {
            return null;
        }

        if (this._canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            return null;
        }

        return this._canvas.worldCamera;
    }

    /// <summary>Registration is the only way a control becomes clickable, so it lives
    /// inside the widget calls: a key a view forgot to register would look perfect in a
    /// screenshot and do nothing at all.</summary>
    public void Register(RectTransform rect, Button button, int layer)
    {
        this.Add(rect, button, layer, null);
    }

    /// <summary>Register a control that also accepts a drag landing on another drag
    /// control. <paramref name="onDrop"/> is called with the rect the release landed on.</summary>
    public void RegisterDrag(RectTransform rect, Button button, int layer, System.Action<RectTransform> onDrop)
    {
        this.Add(rect, button, layer, onDrop);
    }

    private void Add(RectTransform rect, Button button, int layer, System.Action<RectTransform> onDrop)
    {
        if (rect == null || button == null)
        {
            return;
        }

        this.Unregister(rect);
        this._rects.Add(rect);
        this._buttons.Add(button);
        this._layers.Add(layer);
        this._feedback.Add(this.WantsFeedback(rect));
        this._drops.Add(onDrop);
    }

    public void Unregister(RectTransform rect)
    {
        int at = this._rects.IndexOf(rect);
        if (at < 0)
        {
            return;
        }

        this.RemoveAt(at);
    }

    public void UnregisterUnder(Transform root)
    {
        if (root == null)
        {
            return;
        }

        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            RectTransform rect = this._rects[i];
            if (rect == null || rect.IsChildOf(root))
            {
                this.RemoveAt(i);
            }
        }
    }

    private bool WantsFeedback(RectTransform rect)
    {
        Vector2 size = rect.rect.size;
        float width = JcConfig.CanvasWidth;
        float height = JcConfig.CanvasHeight;
        if (this._canvas != null)
        {
            RectTransform canvasRect = this._canvas.transform as RectTransform;
            if (canvasRect != null && canvasRect.rect.width > 1f)
            {
                width = canvasRect.rect.width;
                height = canvasRect.rect.height;
            }
        }

        bool tooWide = size.x > width * FeedbackMaxWidthShare;
        bool tooTall = size.y > height * FeedbackMaxHeightShare;
        return !tooWide && !tooTall;
    }

    private void PruneDead()
    {
        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            if (this._rects[i] == null || this._buttons[i] == null)
            {
                this.RemoveAt(i);
            }
        }
    }

    private void RemoveAt(int index)
    {
        this.ReleaseVisual(index);
        this._rects.RemoveAt(index);
        this._buttons.RemoveAt(index);
        this._layers.RemoveAt(index);
        this._feedback.RemoveAt(index);
        this._drops.RemoveAt(index);
        this._pressedIndex = -1;
        this._dragging = false;
    }

    private void TickPointer()
    {
        UnityEngine.InputSystem.Pointer device = UnityEngine.InputSystem.Pointer.current;
        if (device == null)
        {
            return;
        }

        Vector2 position = device.position.ReadValue();
        this._dragPosition = position;
        if (device.press.wasPressedThisFrame)
        {
            this.BeginPress(position);
        }

        if (device.press.wasReleasedThisFrame)
        {
            this.EndPress(position);
        }
    }

    private void BeginPress(Vector2 position)
    {
        this.ReleaseAll();
        int hit = this.Pick(position);
        this._pressedIndex = hit;
        this._dragging = hit >= 0 && this._drops[hit] != null;
        if (hit < 0)
        {
            return;
        }

        this.PressVisual(hit);
    }

    private void EndPress(Vector2 position)
    {
        int pressed = this._pressedIndex;
        this.ReleaseAll();
        this._pressedIndex = -1;
        this._dragging = false;
        if (pressed < 0 || pressed >= this._rects.Count)
        {
            return;
        }

        int hit = this.Pick(position);
        if (hit == pressed)
        {
            this.Fire(pressed);
            return;
        }

        this.Drop(pressed, hit, position);
    }

    /// <summary>A press that began on a drag control and ended somewhere else. It connects
    /// when the release landed on another drag control, or - while LINK ASSIST is on - near
    /// enough to one.</summary>
    private void Drop(int pressed, int hit, Vector2 position)
    {
        System.Action<RectTransform> handler = this._drops[pressed];
        if (handler == null)
        {
            return;
        }

        int target = hit;
        if (target < 0 || this._drops[target] == null)
        {
            target = this.NearestDragTarget(position, pressed);
        }

        if (target < 0 || target == pressed)
        {
            return;
        }

        handler(this._rects[target]);
    }

    /// <summary>The nearest drag control to a release that missed, within the snap radius.
    /// With the radius at zero this can only ever answer "none", which is the exact-drop
    /// behaviour the setting promises when LINK ASSIST is off.</summary>
    private int NearestDragTarget(Vector2 position, int exclude)
    {
        if (this.SnapRadius <= 0f)
        {
            return -1;
        }

        int topLayer = this.TopLayer();
        Camera camera = this.HitCamera();
        float bestDistance = this.SnapRadius * this.ScreenScale();
        int best = -1;
        for (int i = 0; i < this._rects.Count; i++)
        {
            if (i == exclude || !this.IsLive(i) || this._layers[i] != topLayer || this._drops[i] == null)
            {
                continue;
            }

            Vector2 centre = RectTransformUtility.WorldToScreenPoint(camera, this._rects[i].position);
            float distance = Vector2.Distance(centre, position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }

        return best;
    }

    /// <summary>Canvas units to screen pixels. The canvas matches on height, so one unit is
    /// screenHeight / 2400 pixels and a snap radius written in canvas units means the same
    /// distance on every device.</summary>
    private float ScreenScale()
    {
        if (this._canvas == null)
        {
            return 1f;
        }

        RectTransform canvasRect = this._canvas.transform as RectTransform;
        if (canvasRect == null || canvasRect.rect.height < 1f)
        {
            return 1f;
        }

        return Screen.height / canvasRect.rect.height;
    }

    private void Fire(int index)
    {
        Button button = this._buttons[index];
        if (button == null || !button.interactable || !button.isActiveAndEnabled)
        {
            return;
        }

        button.onClick.Invoke();
    }

    private int TopLayer()
    {
        int top = int.MinValue;
        for (int i = 0; i < this._rects.Count; i++)
        {
            if (!this.IsLive(i))
            {
                continue;
            }

            if (this._layers[i] > top)
            {
                top = this._layers[i];
            }
        }

        return top;
    }

    /// <summary>Highest live layer wins, which is modality; then the NEWEST registration,
    /// because a later sibling is drawn on top of an earlier one.</summary>
    private int Pick(Vector2 position)
    {
        int topLayer = this.TopLayer();
        Camera camera = this.HitCamera();
        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            if (!this.IsLive(i) || this._layers[i] != topLayer)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this._rects[i], position, camera))
            {
                return i;
            }
        }

        return -1;
    }

    private bool IsLive(int index)
    {
        RectTransform rect = this._rects[index];
        Button button = this._buttons[index];
        if (rect == null || button == null)
        {
            return false;
        }

        return rect.gameObject.activeInHierarchy && button.interactable && button.isActiveAndEnabled;
    }

    private void PressVisual(int index)
    {
        if (!this._feedback[index])
        {
            return;
        }

        RectTransform rect = this._rects[index];
        if (rect == null)
        {
            return;
        }

        rect.localScale = Vector3.one * PressScale;
    }

    private void ReleaseVisual(int index)
    {
        RectTransform rect = this._rects[index];
        if (rect == null)
        {
            return;
        }

        rect.localScale = Vector3.one;
    }

    private void ReleaseAll()
    {
        for (int i = 0; i < this._rects.Count; i++)
        {
            this.ReleaseVisual(i);
        }
    }
}
