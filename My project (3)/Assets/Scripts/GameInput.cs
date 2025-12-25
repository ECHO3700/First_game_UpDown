using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    private PlayerInputActions _playerInputActions;
    public event EventHandler OnPlayerAttack;

    private void Awake()
    {
        // Добавлено для сохранения между сценами
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        _playerInputActions = new PlayerInputActions();
        _playerInputActions.Enable();

        _playerInputActions.Combat.Attack.started += PlayeAttack_started;
    }

    private void PlayeAttack_started(InputAction.CallbackContext obj)
    {
        OnPlayerAttack?.Invoke(this, EventArgs.Empty);
    }

    public Vector2 GetMovementVector()
    {
        if (_playerInputActions == null || !_playerInputActions.Player.enabled)
            return Vector2.zero;

        Vector2 inputVector = _playerInputActions.Player.Move.ReadValue<Vector2>();
        return inputVector;
    }

    public Vector3 GetMousePosition()
    {
        if (Mouse.current == null)
            return Vector3.zero;

        Vector3 mousePos = Mouse.current.position.ReadValue();
        return mousePos;
    }

    public void DisableMovement()
    {
        if (_playerInputActions != null)
        {
            _playerInputActions.Disable();
        }
    }

    private void OnDestroy()
    {
        if (_playerInputActions != null)
        {
            _playerInputActions.Combat.Attack.started -= PlayeAttack_started;
        }
    }
}