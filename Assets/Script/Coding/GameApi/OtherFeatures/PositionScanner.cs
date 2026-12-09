
using UnityEngine;
using TMPro;

public class PositionScanner : MonoBehaviour
{
    public Camera playerCamera;
    public TextMeshProUGUI positionText;
    public float scanDistance = 10f;

    private void Start()
    {
        positionText.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool isLooking =
            Physics.Raycast(ray, out RaycastHit hit, scanDistance)
            && hit.transform == transform;

        positionText.gameObject.SetActive(isLooking);

        if (isLooking)
        {
            Vector3 pos = transform.position;

            positionText.transform.position =
                transform.position + (Vector3.up * 2);

            Vector3 direction =
                positionText.transform.position -
                playerCamera.transform.position;

            positionText.transform.rotation =
                Quaternion.LookRotation(direction);

            positionText.text =
                $"X: {pos.x:F1}\nY: {pos.y:F1}\nZ: {pos.z:F1}";
        }
    }
}
