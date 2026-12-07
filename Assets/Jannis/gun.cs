using UnityEngine;
using UnityEngine.XR;
using UnityEngine.InputSystem;

public class gun : MonoBehaviour
{
    
    UnityEngine.XR.InputDevice device;
    bool wasPressed = false;
    public GameObject prefab;
    public static int score = 0;
    public static GameObject canvas;

    void Start()
    {
        canvas = transform.GetChild(0);
        device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    }

    void Update()
    {
        bool isPressed = false;
        device.TryGetFeatureValue(CommonUsages.triggerButton, out isPressed);

        // "Just pressed" (edge detection)
        if (isPressed && !wasPressed)
        {
            Fire();
        }

        wasPressed = isPressed;
    }

    void Fire()
    {  
        Instantiate(prefab, transform.position, Quaternion.identity);
    }
}
