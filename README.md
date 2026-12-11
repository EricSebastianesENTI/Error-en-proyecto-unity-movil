# Error-en-proyecto-unity-movil
Para ver que es lo que le pasa al proyecto


**Sale un error en el HandlOrientation**: NullReferenceException: Object reference not set to an instance of an object
HandleOrientation.HandleCanvas (UnityEngine.Android.AndroidConfiguration config) (at Assets/Scripts/HandleOrientation.cs:17)
HandleOrientation.Awake () (at Assets/Scripts/HandleOrientation.cs:12)


**Sale otro error en el touchButton**: InvalidOperationException: Cannot read value of type 'Vector2' from control '/Simulated Touchscreen/primaryTouch/press' bound to action 'Character/Touch[/Simulated Touchscreen/primaryTouch/press]' (control is a 'TouchPressControl' with value type 'float')
UnityEngine.InputSystem.InputActionState.ReadValue[TValue] (System.Int32 bindingIndex, System.Int32 controlIndex, System.Boolean ignoreComposites) (at ./Library/PackageCache/com.unity.inputsystem@21a28c3a6c83/InputSystem/Actions/InputActionState.cs:2912)
UnityEngine.InputSystem.InputAction+CallbackContext.ReadValue[TValue] () (at ./Library/PackageCache/com.unity.inputsystem@21a28c3a6c83/InputSystem/Actions/InputAction.cs:2420)
InputManager.TouchPerformed (UnityEngine.InputSystem.InputAction+CallbackContext context) (at Assets/Scripts/InputManager.cs:46)
UnityEngine.InputSystem.Utilities.DelegateHelpers.InvokeCallbacksSafe[TValue] (UnityEngine.InputSystem.Utilities.CallbackArray`1[System.Action`1[TValue]]& callbacks, TValue argument, System.String callbackName, System.Object context) (at ./Library/PackageCache/com.unity.inputsystem@21a28c3a6c83/InputSystem/Utilities/DelegateHelpers.cs:46)
UnityEngine.InputSystem.LowLevel.<>c__DisplayClass7_0:<set_onUpdate>b__0(NativeInputUpdateType, NativeInputEventBuffer*)
UnityEngineInternal.Input.NativeInputSystem:NotifyUpdate(NativeInputUpdateType, IntPtr)


