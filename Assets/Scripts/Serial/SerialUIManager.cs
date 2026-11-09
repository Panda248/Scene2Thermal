using TMPro;
using UnityEngine;

public class SerialUIManager : MonoBehaviour
{
    TMP_InputField inputField;
    HandSerial handSerial;
    //string command = "";

    //public void SetCommand(string str)
    //{
    //    command = str;
    //}
    public void SendCommand()
    {
        handSerial?.Send(inputField.text);
    }

    public void ToggleLogging()
    {
        if (handSerial != null)
        {
            handSerial.logSerialData = !handSerial.logSerialData;
            Debug.Log($"Logging is now {(handSerial.logSerialData ? "enabled" : "disabled")}.");
        }
    }

    public void NewLog()
    {
        handSerial.CreateLog();
    }
    void Start()
    {
        inputField = GetComponentInChildren<TMP_InputField>();
        handSerial = FindAnyObjectByType<HandSerial>();
    }
}
