using UnityEngine;

public class KeyboardInputManager : MonoBehaviour
{
    public GameObject gameObjectToChange;
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.A))
        {
            gameObjectToChange.SetActive(true);
        }
        if(Input.GetKeyDown(KeyCode.D))
        {
            gameObjectToChange.SetActive(false);
        }
    }
}
