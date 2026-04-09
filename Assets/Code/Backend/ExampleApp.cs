using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ExampleApp : MonoBehaviour
{
    [Header("Test data")]
    public User user;
    public Environment2D environment2D;
    public Object2D object2D;

    [Header("Panels")]
    public GameObject registerPanel;
    public GameObject loginPanel;
    public GameObject worldSelectPanel;
    public GameObject environmentsPanel;

    [Header("Data")]
    public TMP_InputField emailLogin;
    public TMP_InputField emailReg;
    public TMP_InputField passwordLogin;
    public TMP_InputField passwordReg;
    public TMP_InputField userName;
    public bool justRegistered = false;
    public GameObject loginFout;
    public TMP_Text loginErrorText;
    public GameObject registerFout;
    public TMP_Text registerErrorText;

    [Header("Edit Menu")]
    public GameObject editMenuPanel;

    [Header("Prefabs")]
    public GameObject chairPrefab;
    public GameObject tablePrefab;
    public GameObject plantPrefab;
    public GameObject lampPrefab;
    public Transform objectParent;

    [Header("Environment UI")]
    public List<Environment2D> loadedEnvironments = new List<Environment2D>();
    public TMP_Text[] environmentButtonTexts;

    public TMP_InputField[] environmentNameInputs;
    public TMP_Text[] environmentRenameErrorTexts;

    [Header("Environment Parents")]
    public Transform[] environmentParents;
    public GameObject[] environmentContainers;

    [Header("Dependencies")]
    public UserApiClient userApiClient;
    public Environment2DApiClient enviroment2DApiClient;
    public Object2DApiClient object2DApiClient;


    [ContextMenu("User/Register")]
    public async void Register()
    {
        registerFout?.SetActive(false);
        registerErrorText?.gameObject.SetActive(false);

        user ??= new User();
        user.Email = emailReg.text;
        user.Password = passwordReg.text;

        IWebRequestReponse webRequestResponse = await userApiClient.Register(user);

        switch (webRequestResponse)
        {
            case WebRequestData<string>:
                Debug.Log("Register succes!");

                registerFout?.SetActive(false);
                registerErrorText?.gameObject.SetActive(false);

                justRegistered = true;

                registerPanel.SetActive(false);
                loginPanel.SetActive(true);

                break;

            case WebRequestError errorResponse:
                Debug.Log("Register error: " + errorResponse.ErrorMessage);

                if (registerErrorText != null)
                {
                    registerErrorText.text = "Vul een geldig wachtwoord of e-mail adres in.\nHet kan zijn dat dit mail adres al in gebruik is.";
                    registerErrorText.gameObject.SetActive(true);
                }

                registerFout?.SetActive(true);
                break;

            default:
                throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
        }
    }
    [ContextMenu("User/Login")]
    public async void Login()
    {
        loginFout?.SetActive(false);
        loginErrorText?.gameObject.SetActive(false);

        user ??= new User();
        user.Email = emailLogin.text;
        user.Password = passwordLogin.text;

        IWebRequestReponse webRequestResponse = await userApiClient.Login(user);

        switch (webRequestResponse)
        {
            case WebRequestData<string>:
                Debug.Log("Login succes!");

                loginFout?.SetActive(false);
                loginErrorText?.gameObject.SetActive(false);

                loginPanel.SetActive(false);
                registerPanel.SetActive(false);
                worldSelectPanel.SetActive(true);

                ReadEnvironment2Ds();

                break;

            case WebRequestError errorResponse:
                Debug.Log("Login error: " + errorResponse.ErrorMessage);

                loginErrorText.text = "Login mislukt, vul het juiste e-mail of wachtwoord in.";
                loginErrorText.gameObject.SetActive(true);
                loginFout?.SetActive(true);

                break;
            default:
                throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
        }
    }

    [ContextMenu("Environment2D/Read all")]
    public async void ReadEnvironment2Ds()
    {
        IWebRequestReponse webRequestResponse = await enviroment2DApiClient.ReadEnvironment2Ds();

        switch (webRequestResponse)
        {
            case WebRequestData<List<Environment2D>> dataResponse:
                loadedEnvironments = dataResponse.Data;
                Debug.Log("List of environment2Ds:");

                foreach (Environment2D env in loadedEnvironments)
                {
                    Debug.Log(env.Id + " - " + env.Name + " - SlotIndex: " + env.SlotIndex);
                }

                UpdateEnvironmentButtons();
                break;

            case WebRequestError errorResponse:
                Debug.Log("Read environment2Ds error: " + errorResponse.ErrorMessage);
                break;

            default:
                throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
        }
    }
    public void UpdateEnvironmentButtons()
    {
        for (int i = 0; i < environmentButtonTexts.Length; i++)
        {
            environmentButtonTexts[i].text = "Leeg";
        }

        foreach (Environment2D env in loadedEnvironments)
        {
            Debug.Log("Button update -> slot " + env.SlotIndex + " krijgt naam: " + env.Name);

            if (env.SlotIndex >= 0 && env.SlotIndex < environmentButtonTexts.Length)
            {
                environmentButtonTexts[env.SlotIndex].text = env.Name;
            }
        }
    }
    public void OpenEnvironment(Environment2D selectedEnvironment)
    {
        if (selectedEnvironment == null)
        {
            Debug.LogError("selectedEnvironment is null");
            return;
        }

        environment2D = selectedEnvironment;

        object2D ??= new Object2D();
        object2D.EnvironmentId = selectedEnvironment.Id;

        int index = selectedEnvironment.SlotIndex;

        // Naam in inputveld zetten
        if (index >= 0 && index < environmentNameInputs.Length)
        {
            environmentNameInputs[index].text =
                selectedEnvironment.Name;
        }

        if (index >= 0 && index < environmentParents.Length)
        {
            objectParent = environmentParents[index];
            Debug.Log("objectParent gezet op: " + objectParent.name);
        }
        else
        {
            Debug.LogWarning("Geen objectParent gevonden voor environment index: " + index);
            return;
        }

        // Eerst alles verbergen
        for (int i = 0; i < environmentContainers.Length; i++)
        {
            environmentContainers[i].SetActive(false);
        }

        // Daarna alleen de gekozen environment tonen
        if (index >= 0 && index < environmentContainers.Length)
        {
            environmentContainers[index].SetActive(true);
            Debug.Log("Environment container actief: " + environmentContainers[index].name);
        }

        worldSelectPanel.SetActive(false);
        environmentsPanel.SetActive(true);

        Debug.Log("Environment geopend: " + selectedEnvironment.Name + " | Id: " + selectedEnvironment.Id);

        ReadObject2Ds();
    }
    [ContextMenu("Environment2D/Create")]
    public async void CreateEnvironment2D()
    {
        IWebRequestReponse webRequestResponse = await enviroment2DApiClient.CreateEnvironment(environment2D);

        switch (webRequestResponse)
        {
            case WebRequestData<Environment2D> dataResponse:
                environment2D.Id = dataResponse.Data.Id;
                break;

            case WebRequestError errorResponse:
                Debug.Log("Create environment2D error: " + errorResponse.ErrorMessage);
                break;

            default:
                throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
        }
    }

    [ContextMenu("Environment2D/Delete")]
    public async void DeleteEnvironment2D()
    {
        if (environment2D == null || string.IsNullOrEmpty(environment2D.Id))
        {
            Debug.LogWarning("Geen environment geselecteerd om te verwijderen.");
            return;
        }

        string deletedEnvironmentId = environment2D.Id;

        IWebRequestReponse webRequestResponse = await enviroment2DApiClient.DeleteEnvironment(deletedEnvironmentId);

        switch (webRequestResponse)
        {
            case WebRequestData<string>:
                Debug.Log("Delete environment2D success");

                // Huidige selectie leegmaken
                environment2D = null;
                object2D = null;

                // Edit menu sluiten
                if (editMenuPanel != null)
                {
                    editMenuPanel.SetActive(false);
                }

                // Alle environment containers verbergen
                for (int i = 0; i < environmentContainers.Length; i++)
                {
                    environmentContainers[i].SetActive(false);
                }

                // Objects uit huidige parent verwijderen
                if (objectParent != null)
                {
                    for (int i = objectParent.childCount - 1; i >= 0; i--)
                    {
                        DestroyImmediate(objectParent.GetChild(i).gameObject);
                    }
                }

                // Terug naar world select
                environmentsPanel.SetActive(false);
                worldSelectPanel.SetActive(true);

                // Lijst opnieuw ophalen zodat knoppen direct updaten
                ReadEnvironment2Ds();

                break;

            case WebRequestError errorResponse:
                Debug.Log("Delete environment2D error: " + errorResponse.ErrorMessage);
                break;

            default:
                throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
        }
    }

    public async void RenameEnvironmentByIndex(int index)
    {
        Debug.Log("RenameEnvironmentByIndex aangeroepen voor slot " + index);

        Environment2D env = loadedEnvironments.Find(e => e.SlotIndex == index);

        if (env == null)
        {
            Debug.LogWarning("Geen environment gevonden op slot " + index);
            return;
        }

        if (index < 0 || index >= environmentNameInputs.Length)
        {
            Debug.LogWarning("Geen inputveld gevonden voor slot " + index);
            return;
        }

        string newName = environmentNameInputs[index].text.Trim();

        if (string.IsNullOrWhiteSpace(newName))
        {
            environmentRenameErrorTexts[index].text = "Naam mag niet leeg zijn.";
            environmentRenameErrorTexts[index].gameObject.SetActive(true);
            return;
        }

        env.Name = newName;
  

        IWebRequestReponse response = await enviroment2DApiClient.UpdateEnvironment(env);

        switch (response)
        {
            case WebRequestData<Environment2D> data:

                Debug.Log("Naam aangepast naar: " + data.Data.Name);

                environmentRenameErrorTexts[index].gameObject.SetActive(false);

                ReadEnvironment2Ds();

                break;

            case WebRequestData<string>:

                Debug.Log("Naam aangepast (string response)");

                environmentRenameErrorTexts[index].gameObject.SetActive(false);

                ReadEnvironment2Ds();

                break;

            case WebRequestError error:

                Debug.Log("Rename error: " + error.ErrorMessage);

                environmentRenameErrorTexts[index].text =
                    error.ErrorMessage;

                environmentRenameErrorTexts[index].gameObject.SetActive(true);

                break;

            default:

                Debug.LogWarning("Onbekende response type: " + response.GetType());

                ReadEnvironment2Ds();

                break;
        }
    }

    public void RenameEnvironmentSlot0()
    {
        RenameEnvironmentByIndex(0);
    }

    public void RenameEnvironmentSlot1()
    {
        RenameEnvironmentByIndex(1);
    }

    public void RenameEnvironmentSlot2()
    {
        RenameEnvironmentByIndex(2);
    }

    public void RenameEnvironmentSlot3()
    {
        RenameEnvironmentByIndex(3);
    }

    public void RenameEnvironmentSlot4()
    {
        RenameEnvironmentByIndex(4);
    }

    public void OpenEnvironmentSlot0() => OpenEnvironmentByIndex(0);
    public void OpenEnvironmentSlot1() => OpenEnvironmentByIndex(1);
    public void OpenEnvironmentSlot2() => OpenEnvironmentByIndex(2);
    public void OpenEnvironmentSlot3() => OpenEnvironmentByIndex(3);
    public void OpenEnvironmentSlot4() => OpenEnvironmentByIndex(4);

    public void CreateOrOpenEnvironmentSlot0() => CreateOrOpenEnvironmentByIndex(0);
    public void CreateOrOpenEnvironmentSlot1() => CreateOrOpenEnvironmentByIndex(1);
    public void CreateOrOpenEnvironmentSlot2() => CreateOrOpenEnvironmentByIndex(2);
    public void CreateOrOpenEnvironmentSlot3() => CreateOrOpenEnvironmentByIndex(3);
    public void CreateOrOpenEnvironmentSlot4() => CreateOrOpenEnvironmentByIndex(4);

    public void OpenEnvironmentByIndex(int index)
    {
        Environment2D env = loadedEnvironments.Find(e => e.SlotIndex == index);

        if (env == null)
        {
            Debug.LogWarning("Geen environment op slot " + index);
            return;
        }

        OpenEnvironment(env);
    }
    public async void CreateOrOpenEnvironmentByIndex(int index)
    {
        if (index < 0 || index > 4)
        {
            Debug.LogWarning("Ongeldige environment index: " + index);
            return;
        }

        // Als er al een environment in dit slot zit -> open die
        Environment2D existingEnvironment = loadedEnvironments.Find(e => e.SlotIndex == index);

        if (existingEnvironment != null)
        {
            OpenEnvironment(existingEnvironment);
            return;
        }

        // Anders: nieuwe environment maken
        environment2D ??= new Environment2D();

        environment2D.Id = "";
        environment2D.Name = "Environment " + (index + 1);
        environment2D.MaxLength = 200;
        environment2D.MaxHeight = 100;
        environment2D.SlotIndex = index;

        IWebRequestReponse webRequestResponse = await enviroment2DApiClient.CreateEnvironment(environment2D);

        switch (webRequestResponse)
        {
            case WebRequestData<Environment2D> dataResponse:
                Debug.Log("Nieuwe environment aangemaakt: " + dataResponse.Data.Name);

                environment2D = dataResponse.Data;

                // lijst opnieuw ophalen zodat knoptekst/slot direct klopt
                await RefreshEnvironmentsAndOpenNewest(index);
                break;

            case WebRequestError errorResponse:
                Debug.Log("Create environment2D error: " + errorResponse.ErrorMessage);
                break;

            default:
                throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
        }
    }
    private async Awaitable RefreshEnvironmentsAndOpenNewest(int index)
    {
        IWebRequestReponse webRequestResponse = await enviroment2DApiClient.ReadEnvironment2Ds();

        switch (webRequestResponse)
        {
            case WebRequestData<List<Environment2D>> dataResponse:
                loadedEnvironments = dataResponse.Data;
                UpdateEnvironmentButtons();

                Environment2D env = loadedEnvironments.Find(e => e.SlotIndex == index);
                if (env != null)
                {
                    OpenEnvironment(env);
                }
                else
                {
                    Debug.LogWarning("Geen environment gevonden op slot " + index);
                }
                break;

            case WebRequestError errorResponse:
                Debug.Log("Read environment2Ds error: " + errorResponse.ErrorMessage);
                break;

            default:
                throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
        }
    }


    [ContextMenu("Object2D/Read all")]
    public async void ReadObject2Ds()
    {
        IWebRequestReponse webRequestResponse = await object2DApiClient.ReadObject2Ds(object2D.EnvironmentId);

        switch (webRequestResponse)
        {
            case WebRequestData<List<Object2D>> dataResponse:
                List<Object2D> object2Ds = dataResponse.Data;
                Debug.Log("List of object2Ds:");

                if (objectParent != null)
                {
                    for (int i = objectParent.childCount - 1; i >= 0; i--)
                    {
                        Transform child = objectParent.GetChild(i);
                        DestroyImmediate(child.gameObject);
                    }
                }

                foreach (Object2D obj in object2Ds)
                {
                    Debug.Log(obj.Id);

                    GameObject prefab = GetPrefabById(obj.PrefabId);
                    if (prefab == null)
                        continue;

                    GameObject spawnedObject = Instantiate(prefab);
                    spawnedObject.transform.SetParent(objectParent, false);
                    spawnedObject.transform.SetAsLastSibling();
                    
                    Debug.Log("Spawned onder parent: " + spawnedObject.transform.parent.name);

                    RectTransform rectTransform = spawnedObject.GetComponent<RectTransform>();
                    if (rectTransform != null)
                    {
                        rectTransform.anchoredPosition = new Vector2(obj.PositionX, obj.PositionY);
                        rectTransform.localScale = new Vector3(obj.ScaleX, obj.ScaleY, 1f);
                        rectTransform.rotation = Quaternion.Euler(0, 0, obj.RotationZ);

                        if (rectTransform.sizeDelta.x == 0 || rectTransform.sizeDelta.y == 0)
                        {
                            rectTransform.sizeDelta = new Vector2(100, 100);
                        }
                    }

                    DraggableObject draggable = spawnedObject.GetComponent<DraggableObject>();
                    if (draggable == null)
                    {
                        draggable = spawnedObject.AddComponent<DraggableObject>();
                    }
                    draggable.Init(obj, this);
                }
                break;

            case WebRequestError errorResponse:
                Debug.Log("Read object2Ds error: " + errorResponse.ErrorMessage);
                break;

            default:
                throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
        }
    }

    [ContextMenu("Object2D/Create")]
    public async void CreateObject2D()
    {
        IWebRequestReponse webRequestResponse = await object2DApiClient.CreateObject2D(object2D);

        switch (webRequestResponse)
        {
            case WebRequestData<Object2D> dataResponse:
                object2D.Id = dataResponse.Data.Id;
                break;

            case WebRequestError errorResponse:
                Debug.Log("Create object2D error: " + errorResponse.ErrorMessage);
                break;

            default:
                throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
        }
    }

    [ContextMenu("Object2D/Update")]
    public async void UpdateObject2D()
    {
        IWebRequestReponse webRequestResponse = await object2DApiClient.UpdateObject2D(object2D);

        switch (webRequestResponse)
        {
            case WebRequestData<string>:
                Debug.Log("Update object2D success");
                break;

            case WebRequestError errorResponse:
                Debug.Log("Update object2D error: " + errorResponse.ErrorMessage);
                break;

            default:
                throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
        }
    }

    public async void UpdateObjectPosition(Object2D updatedObject)
    {
        IWebRequestReponse webRequestResponse = await object2DApiClient.UpdateObject2D(updatedObject);

        switch (webRequestResponse)
        {
            case WebRequestData<string>:
                Debug.Log("Object positie geüpdatet!");
                break;

            case WebRequestError errorResponse:
                Debug.Log("Update object2D error: " + errorResponse.ErrorMessage);
                break;

            default:
                throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
        }
    }



    private GameObject GetPrefabById(string prefabId)
    {
        switch (prefabId.ToLower())
        {

            case "chair":
                return chairPrefab;
            case "table":
                return tablePrefab;
            case "plant":
                return plantPrefab;
            case "lamp":
                return lampPrefab;
            default:
                Debug.LogWarning("Unknown prefabId: " + prefabId);
                return null;
        }
    }
    public void Logout()
    {
        Debug.Log("User uitgelogd");

        // Token verwijderen
        userApiClient.webClient.ClearToken();

        // Panels resetten
        environmentsPanel.SetActive(false);
        worldSelectPanel.SetActive(false);
        registerPanel.SetActive(false);
        loginPanel.SetActive(true);

        // Input velden leegmaken (optioneel maar netjes)
        emailLogin.text = "";
        passwordLogin.text = "";

        // Lijst resetten
        loadedEnvironments.Clear();

        // Objects verwijderen uit scene
        if (objectParent != null)
        {
            for (int i = objectParent.childCount - 1; i >= 0; i--)
            {
                Destroy(objectParent.GetChild(i).gameObject);
            }
        }
    }
    public void BackToWorldSelection()
    {
        environmentsPanel.SetActive(false);
        worldSelectPanel.SetActive(true);
        editMenuPanel.SetActive(false);

        for (int i = 0; i < environmentContainers.Length; i++)
        {
            environmentContainers[i].SetActive(false);
        }
    }

    public void ToggleEditMenu()
    {
        if (editMenuPanel == null)
            return;

        editMenuPanel.SetActive(!editMenuPanel.activeSelf);
    }

    public async void AddNewObject(string prefabId)
    {
        if (environment2D == null)
        {
            Debug.LogError("Geen environment geopend");
            return;
        }

        if (objectParent == null)
        {
            Debug.LogError("objectParent is null");
            return;
        }

        Object2D newObject = new Object2D
        {
            Id = "",
            EnvironmentId = environment2D.Id,
            PrefabId = prefabId,
            PositionX = 0,
            PositionY = 0,
            ScaleX = 1,
            ScaleY = 1,
            RotationZ = 0,
            SortingLayer = 1
        };

        IWebRequestReponse webRequestResponse = await object2DApiClient.CreateObject2D(newObject);

        switch (webRequestResponse)
        {
            case WebRequestData<Object2D> dataResponse:
                Debug.Log("Object toegevoegd: " + dataResponse.Data.Id);

                object2D ??= new Object2D();
                object2D.EnvironmentId = environment2D.Id;

                ReadObject2Ds();
                break;

            case WebRequestError errorResponse:
                Debug.LogError("Create object error: " + errorResponse.ErrorMessage);
                break;

            default:
                Debug.LogError("Onbekende response bij AddNewObject");
                break;
        }
    }
    public void AddChair()
    {
        AddNewObject("chair");
    }
    public void AddTable()
    {
        AddNewObject("table");
    }

    public void AddPlant()
    {
        AddNewObject("plant");
    }

    public void AddLamp()
    {
        AddNewObject("lamp");
    }
}