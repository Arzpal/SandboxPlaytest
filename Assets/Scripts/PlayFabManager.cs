using PlayFab;
using PlayFab.ClientModels;
using System.Collections.Generic;
using UnityEngine;

public class PlayFabManager : MonoBehaviour
{
    void Start()
    {
        Login();
    }

    void Login()
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = SystemInfo.deviceUniqueIdentifier,
            CreateAccount = true
        };
        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
    }

    void OnLoginSuccess(LoginResult result)
    {
        Debug.Log("¡Login exitoso! PlayFab ID: " + result.PlayFabId);
        SavePlayerData();
    }

    void OnLoginFailure(PlayFabError error)
    {
        Debug.LogError("Error en login: " + error.GenerateErrorReport());
    }

    // ---- Player Data ----
    void SavePlayerData()
    {
        var request = new UpdateUserDataRequest
        {
            Data = new Dictionary<string, string>
            {
                { "Level", "5" },
                { "Nombre", "Arzpal" }
            }
        };
        PlayFabClientAPI.UpdateUserData(request, OnDataSend, OnError);
    }

    void OnDataSend(UpdateUserDataResult result)
    {
        Debug.Log("¡Datos guardados! Ahora los leo de vuelta...");
        LoadPlayerData();
    }

    void LoadPlayerData()
    {
        PlayFabClientAPI.GetUserData(new GetUserDataRequest(), OnDataReceived, OnError);
    }

    void OnDataReceived(GetUserDataResult result)
    {
        if (result.Data != null && result.Data.ContainsKey("Level"))
            Debug.Log("Datos leídos → Level: " + result.Data["Level"].Value
                + " | Nombre: " + result.Data["Nombre"].Value);
        else
            Debug.Log("No hay datos guardados aún.");

        GrantCurrency();
    }

    // ---- Moneda virtual ----
    void GrantCurrency()
    {
        var request = new AddUserVirtualCurrencyRequest
        {
            VirtualCurrency = "GD",
            Amount = 100
        };
        PlayFabClientAPI.AddUserVirtualCurrency(request, OnCurrencyGranted, OnError);
    }

    void OnCurrencyGranted(ModifyUserVirtualCurrencyResult result)
    {
        Debug.Log("¡+100 GD! Balance ahora: " + result.Balance);
        SpendCurrency();
    }

    void SpendCurrency()
    {
        var request = new SubtractUserVirtualCurrencyRequest
        {
            VirtualCurrency = "GD",
            Amount = 30
        };
        PlayFabClientAPI.SubtractUserVirtualCurrency(request, OnCurrencySpent, OnError);
    }

    void OnCurrencySpent(ModifyUserVirtualCurrencyResult result)
    {
        Debug.Log("¡-30 GD gastadas! Balance final: " + result.Balance);
    }

    void OnError(PlayFabError error)
    {
        Debug.LogError("Error PlayFab: " + error.GenerateErrorReport());
    }
}