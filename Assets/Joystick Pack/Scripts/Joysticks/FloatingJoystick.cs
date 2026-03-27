using UnityEngine.EventSystems;

public class FloatingJoystick : Joystick {
    private static FloatingJoystick instance;

    public static FloatingJoystick Instance {
        get {
            if (instance == null) {
                instance = FindFirstObjectByType<FloatingJoystick>();
            }

            return instance;
        }
    }

    protected override void Start() {
        base.Start();
        background.gameObject.SetActive(false);
    }

    public override void OnPointerDown(PointerEventData eventData) {
        background.anchoredPosition = ScreenPointToAnchoredPosition(eventData.position);
        background.gameObject.SetActive(true);
        base.OnPointerDown(eventData);
    }

    public override void OnPointerUp(PointerEventData eventData) {
        background.gameObject.SetActive(false);
        base.OnPointerUp(eventData);
    }
}