using Unity.Cinemachine;
using UnityEngine;

public class PanelControllers : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject codePanel;
    public PlayerController playerMovement;
    public CinemachineInputAxisController cameraInput;

    void Start()
    {
        pausePanel.SetActive(false);
        codePanel.SetActive(false);
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Tab) && !pausePanel.activeSelf)
        {
            codePanel.SetActive(!codePanel.activeSelf);
            if (codePanel.activeSelf)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                playerMovement.enabled = false;
                cameraInput.enabled = false;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                playerMovement.enabled = true;
                cameraInput.enabled = true;
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            codePanel.SetActive(false);
            pausePanel.SetActive(!pausePanel.activeSelf);
            if (pausePanel.activeSelf)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                playerMovement.enabled = false;
                cameraInput.enabled = false;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                playerMovement.enabled = true;
                cameraInput.enabled = true;
            }
        }
    }

    public void ClosePause()
    {
        pausePanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        playerMovement.enabled = true;
        cameraInput.enabled = true;
    }
}