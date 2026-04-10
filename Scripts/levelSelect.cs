using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; 

public class levelSelect : MonoBehaviour
{
    public Button[] lvlButton; 
    AudioManager audioManager;

    private void Awake()
    {
        audioManager = AudioManager.instance;
        if (audioManager == null)
        {
            Debug.LogWarning("AudioManager not found!");
        }

        
        int unlockedLevel = PlayerPrefs.GetInt("unlockedLevel", 1); 

        for (int i = 0; i < lvlButton.Length; i++)
        {
            if (i < unlockedLevel)
            {
                lvlButton[i].interactable = true;
            }
            else
            {
                lvlButton[i].interactable = false;
                lvlButton[i].GetComponent<Image>().color = new Color(0.4f, 0.4f, 0.4f); 
            }
        }
    }

    public void levelMenu(int sceneId)
    {
        if (audioManager != null)
        {
            if (sceneId == 1)
                audioManager.PlayMusic(audioManager.lvl1bgMusic);
            else if (sceneId == 2)
                audioManager.PlayMusic(audioManager.lvl2bgMusic);
            else if (sceneId == 3)
                audioManager.PlayMusic(audioManager.lvl3bgMusic);

            
        }

        SceneManager.LoadScene(sceneId);
    }

    public void back()
    {
        Debug.Log("home");
        Time.timeScale = 1f;
        SceneManager.LoadScene("Mainmenu");
    }

    public void sound()
    {
        if (audioManager != null)
            audioManager.playSFX(audioManager.click, 1);
    }
}
