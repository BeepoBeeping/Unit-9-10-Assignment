using UnityEngine;

public class LevelManager : MonoBehaviour
{
    private void Start()
    {
        AudioManager.instance.PlayClip("MainLevel");
        AudioManager.instance.StopClip("MainMenu");
    }
}
