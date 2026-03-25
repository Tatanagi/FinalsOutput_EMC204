using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    public GameObject winUI;      // Panel or Text

    private void Start()
    {
        // Hide UI at start
        if (winUI != null)
            winUI.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Show UI
            if (winUI != null)
                winUI.SetActive(true);

            // Unlock cursor for clicking buttons (optional)
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

 
 
}