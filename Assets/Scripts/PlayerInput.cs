using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private IPlayerController player;

    void Awake()
    {
        player = GetComponent<IPlayerController>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) player.StartJump();
        if (Input.GetKey(KeyCode.Space)) player.HoldJump();
        if (Input.GetKeyUp(KeyCode.Space)) player.EndJump();
    }
}