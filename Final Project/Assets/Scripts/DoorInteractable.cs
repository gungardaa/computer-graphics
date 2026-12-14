using UnityEngine;

public class DoorInteractable : MonoBehaviour, IInteractable // Tambahkan IInteractable
{
    [Header("Pengaturan Pintu")]
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float smoothSpeed = 5f;

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion targetRotation;

    void Start()
    {
        closedRotation = transform.rotation;
        targetRotation = closedRotation;
    }

    void Update()
    {
        // Hanya animasi buka/tutup yang tersisa di sini
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * smoothSpeed);
    }

    // Ubah ToggleDoor menjadi public Interact()
    public void Interact() 
    {
        isOpen = !isOpen;

        if (isOpen)
            targetRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        else
            targetRotation = closedRotation;
    }
}