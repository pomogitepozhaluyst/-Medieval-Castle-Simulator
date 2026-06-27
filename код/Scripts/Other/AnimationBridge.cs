using UnityEngine;

public class AnimationBridge : MonoBehaviour
{
    public Parameters parameters;
    public void Execute(string methodName)
    {
        parameters.currentWeapon.SendMessage(methodName, SendMessageOptions.DontRequireReceiver);
    }
}