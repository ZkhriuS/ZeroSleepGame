using UnityEngine.EventSystems;

public class FloatingJoystick : Joystick {
    private static FloatingJoystick instance;
    public bool block;

    public static FloatingJoystick Instance {
        get {
            if (instance == null) {
                instance = FindFirstObjectByType<FloatingJoystick>();
            }

            return instance;
        }
    }

    public void SetBlock(bool active) {
        block = active;

        if (block) {
            input = UnityEngine.Vector2.zero;
        }
    }

    protected override void Start() {
        base.Start();
        background.gameObject.SetActive(false);
    }

    public override void OnPointerDown(PointerEventData eventData) {
        if (block) {
            return;
        }
        background.anchoredPosition = ScreenPointToAnchoredPosition(eventData.position);
        background.gameObject.SetActive(true);
        base.OnPointerDown(eventData);
    }

    public override void OnPointerUp(PointerEventData eventData) {
        if (block) {
            return;
        }
        background.gameObject.SetActive(false);
        base.OnPointerUp(eventData);
    }
}