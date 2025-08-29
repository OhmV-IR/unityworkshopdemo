using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class Headlamp : NetworkBehaviour
{
    [SerializeField] private Light lampLight;
    private InputAction lampToggleAction;
    private NetworkVariable<bool> lampOn = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    private void Start()
    {
        lampToggleAction = InputSystem.actions.FindAction("LampToggle");
    }

    public override void OnNetworkSpawn()
    {
        lampOn.OnValueChanged += OnHeadlightChange;
    }

    private void OnHeadlightChange(bool wasOn, bool isOn)
    {
        lampLight.enabled = isOn;
    }

    private void Update()
    {
        if (!IsOwner || !IsSpawned) return;
        if (lampToggleAction.WasPressedThisFrame())
        {
            lampOn.Value = !lampOn.Value;
        }
    }
}
