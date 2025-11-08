using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.UI;

public class ESC : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] Button escButton;
    [SerializeField] Button Yes;
    [SerializeField] Button No;
    void Start()
    {
        escButton.onClick.AddListener(ShowPanel);
        Yes.onClick.AddListener(SelectYes);
        No.onClick.AddListener(SelectNo);
    }
    public void ShowPanel()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void SelectYes()
    {
        Application.Quit();
    }
    public void SelectNo()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }
}