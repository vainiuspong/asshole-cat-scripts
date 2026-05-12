using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TitleScreen : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] GameObject titlePanel;
    [SerializeField] GameObject howToPlayPanel;
    [SerializeField] GameObject hintPanel;


    [Header("Title Text")]
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI subtitleText;

    [Header("Settings")]
    [SerializeField] string gameSceneName;


    Vector3 titleStartPos;

    void Start()
    {
        // Show cursor on title screen
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Make sure title is showing and how to play is hidden
        if (titlePanel != null) titlePanel.SetActive(true);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);

        if (titleText != null)
            titleStartPos = titleText.transform.localPosition;
    }

    void Update()
    {

    }

    // -- Button functions -------------------------------------------

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void ShowHowToPlay()
    {
        if (titlePanel != null) titlePanel.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(true);
    }

    public void BackToTitle()
    {
        if (titlePanel != null) titlePanel.SetActive(true);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
    }

    public void ShowHints()
    {
        if (titlePanel != null) titlePanel.SetActive(false);
        if (hintPanel != null) hintPanel.SetActive(true);
    }

    public void BackFromHints()
    {
        if (titlePanel != null) titlePanel.SetActive(true);
        if (hintPanel != null) hintPanel.SetActive(false);
    }

}