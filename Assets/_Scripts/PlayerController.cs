
using System;
using System.Numerics;
using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private float speed = 3f;
    private Camera _mainCamera;
    private UnityEngine.Vector3 _mouseInput = UnityEngine.Vector3.zero;

    private void Initialize() {
        _mainCamera = Camera.main;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        Initialize();
    }

    private void Update()
    {
        if (!IsOwner || !Application.isFocused) return;

        _mouseInput.x = Input.mousePosition.x;
        _mouseInput.y = Input.mousePosition.y;
        _mouseInput.z = Mathf.Abs(_mainCamera.transform.position.z); // Distance from camera


        UnityEngine.Vector3 mouseWorldCoordinates = _mainCamera.ScreenToWorldPoint(_mouseInput);
        mouseWorldCoordinates.z = 0f; // Keep only the horizontal plane

        transform.position = UnityEngine.Vector3.MoveTowards(transform.position, mouseWorldCoordinates, speed * Time.deltaTime);

        if (mouseWorldCoordinates != transform.position)
        {
            UnityEngine.Vector3 targetDirection = mouseWorldCoordinates - transform.position;
            targetDirection.z = 0f; // Keep only the horizontal direction
            transform.up = targetDirection;
        }

         
    }
}
