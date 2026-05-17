using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class TutorialMenu : MonoBehaviour
{
    private readonly List<InputAction> _actions = new ();
    private VisualElement _container;
    
    private void Awake()
    {
        var map = InputSystem.actions.FindActionMap("Car", true);
        map.Enable();
        _actions.Add(map.FindAction("Acceleration", true));
        _actions.Add(map.FindAction("Steer", true));

        _actions.Add(map.FindAction("Turbo", true));
        _actions.Add(map.FindAction("Fire", true));
        _actions.Add(map.FindAction("Trick", true));

        var ui = GetComponent<UIDocument>().rootVisualElement;
        _container = ui.Q<VisualElement>("ControlsContainer");
        
        UpdateMenu();
    }

    private void OnEnable()
    {
        InputSystem.onDeviceChange += InputSystemOnonDeviceChange;
    }
    private void OnDisable()
    {
        InputSystem.onDeviceChange -= InputSystemOnonDeviceChange;
    }

    private void InputSystemOnonDeviceChange(InputDevice arg1, InputDeviceChange arg2)
    {
        UpdateMenu();
    }

    void UpdateMenu()
    {
        Debug.Log("Cleared UI!");
        _container.Clear();
        foreach (var inputAction in _actions)
        {
            var labelTxt = $"{inputAction.name}: {inputAction.GetBindingDisplayString()}";
            Debug.Log("LABEL: "+ labelTxt);
            var label = new Label
            {
                text = labelTxt
            };
            label.AddToClassList("tutorial");
            _container.Add(label);
        }
    }
}
