using UnityEngine;

public class UIContollerScript : MonoBehaviour
{
    [SerializeField] Canvas playerUI;
    [SerializeField] Canvas fileBrowserUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DisableUIs();
        if (playerUI != null)
        {
            playerUI.gameObject.SetActive(true);
        }
        var playerUIScript = playerUI.GetComponent<PlayerUIScript>();
        if(playerUIScript!=null)
            playerUIScript.OnOpenFilePicker += SwitchFilePicker;
        var fileBrowserUIScript = fileBrowserUI.GetComponent<FileBrowserUIScript>();
        if (fileBrowserUIScript != null)
            fileBrowserUIScript.OnClosed += SwitchPlayer;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void SwitchFilePicker()
    {
        if (fileBrowserUI != null)
        {
            DisableUIs();
            fileBrowserUI.gameObject.SetActive(true);
        }
    }
    private void SwitchPlayer()
    {
        if (playerUI != null)
        {
            DisableUIs();
            playerUI.gameObject.SetActive(true);
        }
    }

    private void DisableUIs()
    {
        if(playerUI != null)
            playerUI.gameObject.SetActive(false);
        if(fileBrowserUI != null)
            fileBrowserUI.gameObject.SetActive(false);
    }


}
