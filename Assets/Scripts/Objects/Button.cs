using UnityEngine;

public class Button : MonoBehaviour
{
    public string FunctionName;
    public MonoBehaviour functionHost;
    public void OnInteract()
    {
        functionHost.SendMessage(FunctionName);
    }
}
