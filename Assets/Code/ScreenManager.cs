using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class ScreenManager : MonoBehaviour
{
    [Header("Home")]
    public GameObject accountScene;
    public GameObject worldsScene;
    public TMP_Text naamText;


    [Header("Account")]
    public GameObject loginScreen;
    public GameObject registerScreen;
    public Button buttonRegisterScreen;
    public Button buttonLoginScreen;
    public Color activeColor;
    public Color inactiveColor;




    // public void Start()
    // {
    //     SceneManager.LoadScene("HomeScene");
    // }



    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
        Debug.Log("Button pressed!");
    }
    public void GoToHome()
    {
        SceneData.skipIntro = true;
        SceneData.fromIntro = false;
        SceneManager.LoadScene("HomeScene");
        Debug.Log("Button pressed!");
    }

    public void GoToLogin()
    {
        registerScreen.SetActive(false);
        loginScreen.SetActive(true);
        buttonRegisterScreen.image.color = inactiveColor;
        buttonLoginScreen.image.color = activeColor;
    }
    public void GoToRegister()
    {
        buttonRegisterScreen.image.color = activeColor;
        buttonLoginScreen.image.color = inactiveColor;
    }


}
public static class SceneData
{
    public static bool skipIntro = false;
    public static bool fromIntro = false;
}
