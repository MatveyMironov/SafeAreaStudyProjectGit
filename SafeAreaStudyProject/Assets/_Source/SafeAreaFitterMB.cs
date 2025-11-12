using UnityEngine;

[RequireComponent (typeof(RectTransform))]
public class SafeAreaFitterMB : MonoBehaviour
{
    private RectTransform _transform;

    private float _screenWidth;
    private float _screenHeight;
    private ScreenOrientation _screenOrientation;
    private Rect _screenSafeArea;

    private void Awake()
    {
        _transform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        Fit();
    }

    private void Update()
    {
        if (Screen.width != _screenWidth ||
            Screen.height != _screenHeight ||
            Screen.orientation != _screenOrientation ||
            Screen.safeArea != _screenSafeArea)
        {
            Fit();
        }
    }

    private void Fit()
    {
        _screenWidth = Screen.width;
        _screenHeight = Screen.height;
        _screenOrientation = Screen.orientation;
        _screenSafeArea = Screen.safeArea;

        float xMin = _screenSafeArea.x / _screenWidth;
        float yMin = _screenSafeArea.y / _screenHeight;
        float xMax = _screenSafeArea.xMax / _screenWidth;
        float yMax = _screenSafeArea.yMax / _screenHeight;

        _transform.anchorMin = new Vector2(xMin, yMin);
        _transform.anchorMax = new Vector2(xMax, yMax);
    }
}
