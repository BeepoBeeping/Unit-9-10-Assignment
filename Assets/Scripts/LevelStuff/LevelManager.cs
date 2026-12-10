using UnityEngine;

public class LevelManager : MonoBehaviour
{
    VolumeSettings vol;
    

    private void Start()
    {
        AudioManager.instance.PlayClip("MainLevel");
        AudioManager.instance.StopClip("MainMenu");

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
