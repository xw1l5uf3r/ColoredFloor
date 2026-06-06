using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MenuActions : MonoBehaviour
{
    public static bool hasLose = false;

    [SerializeField] private TextMeshProUGUI loseText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (hasLose && loseText != null)
        {
            loseText.text = "Вы проиграли!";
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartAction()
    {
        SceneManager.LoadScene(1);
    }
    public void ExitAction()
    {
        Application.Quit();
    }
}
