using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public TMP_Dropdown difficultyDropdown;

    public void StartGame()
    {
        // 把難度存起來
        PlayerPrefs.SetInt("Difficulty", difficultyDropdown.value);
        // 載入遊戲場景
        SceneManager.LoadScene("SampleScene");
    }
}