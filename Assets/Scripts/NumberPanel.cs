using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 掛在 NumberPanel 上
public class NumberPanel : MonoBehaviour
{
    public GameObject buttonPrefab;
    public InputManager inputManager;

    private Button[] buttons = new Button[9]; // 存按鈕

    void Start()
    {
        for (int i = 1; i <= 9; i++)
        {
            int num = i;
            GameObject btn = Instantiate(buttonPrefab, transform);
            btn.GetComponentInChildren<TextMeshProUGUI>().text = num.ToString();
            
            Button button = btn.GetComponent<Button>();
            buttons[i - 1] = button; // 存起來
            
            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                inputManager.InputNumber(num);
            });
        }
    }

    public void DisableButton(int num)
    {
        buttons[num - 1].interactable = false; // 無法點擊
    }

    public void EnableAllButtons()
    {
        for (int i = 0; i < buttons.Length; i++)
            buttons[i].interactable = true;
    }
}
