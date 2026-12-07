using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    VolumeSettings vol;
    private void Start()
    {
        AudioManager.instance.PlayClip("MainMenu");
        AudioManager.instance.StopClip("MainLevel");

        if (vol.mute == true)
        {
            vol.mute = true;
        }
        else
        {
            vol.mute = false;
        }
    }
}
