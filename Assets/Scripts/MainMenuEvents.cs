using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuEvents : MonoBehaviour//https://www.youtube.com/watch?v=_jtj73lu2Ko Responsible for most of this script
{
    private UIDocument document;

    private Button button;

    private void Awake()
    {
        document = GetComponent<UIDocument>();

        button = document.rootVisualElement.Q("Start_Game_Button") as Button;

        button.RegisterCallback<ClickEvent>(OnPlayGameClick);



    }

    private void OnPlayGameClick(ClickEvent evt)
    {
        Debug.Log("Started game");
        SceneManager.LoadScene("MainScene");
    }

    private void OnDisable()
    {
        button.UnregisterCallback<ClickEvent>(OnPlayGameClick);
    }

}
