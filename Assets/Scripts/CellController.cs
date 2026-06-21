using UnityEngine;
using TMPro;

using UnityEngine.UI;
// 幫每個格子加上邏輯
public class CellController : MonoBehaviour
{
    public TextMeshProUGUI text;
    public int row;
    public int col;
    private int value = 0;
    private bool isGiven = false;

    public Image background; // 加這個

    public GameObject candidatePanel;
    private TextMeshProUGUI[] candidateTexts = new TextMeshProUGUI[9];

    private bool[] candidates = new bool[9]; // 記錄哪些候選數字被勾選
    void Start()
    {
        background = GetComponent<Image>();

        GridLayoutGroup grid = candidatePanel.GetComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(26, 26);
        grid.spacing = Vector2.zero;

        // 生成 9 個候選數字 Text
        for (int i = 0; i < 9; i++)
        {
            GameObject obj = new GameObject("Candidate" + (i + 1));
            obj.transform.SetParent(candidatePanel.transform);
            TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = "";
            tmp.fontSize = 28;
            tmp.color = new Color(0.5f, 0.5f, 0.5f);
            tmp.alignment = TextAlignmentOptions.Center;
            candidateTexts[i] = tmp;
        }

        candidatePanel.SetActive(false);

        GetComponent<Button>().onClick.AddListener(() =>
        {
            FindFirstObjectByType<InputManager>().SelectCell(this);
        });
    }

    public void SetValue(int val, bool given, bool hint = false)
    {
        value = val;
        isGiven = given;
        text.text = val == 0 ? "" : val.ToString();

        if (hint)
            text.color = new Color(0f, 0.6f, 0f);
        else
            text.color = isGiven ? Color.black : new Color(0.2f, 0.4f, 0.8f);
    }

    public int GetValue() => value;
    public bool IsGiven() => isGiven;

    public void SetHighlight(bool on)
    {
        background.color = on ? new Color(0.7f, 0.9f, 1f) : Color.white;
    }

    // 把格子的數字顏色變成紅色
    public void SetWrong()
    {
        // Debug.Log("SetWrong called");
        text.color = Color.red;
    }

    public void SetRelatedHighlight(bool on)
    {
        if (background == null) return;

        if (on)
            background.color = new Color(0.85f, 0.92f, 1f);
        else
            background.color = Color.white;
    }

    public void SetSameNumberHightlight(bool on)
    {
        if (on)
            background.color = new Color(0.8f, 0.85f, 1f);
        else
            background.color = Color.white;
    }

    public void ToggleCandidate(int num)
    {
        // 如果已經有大數字，不能筆記
        if (value != 0) return;

        candidates[num - 1] = !candidates[num - 1];

        // 更新顯示
        candidatePanel.SetActive(true);
        for (int i = 0; i < 9; i++)
        {
            candidateTexts[i].text = candidates[i] ? (i + 1).ToString() : "";
        }

        // 如果全部取消，隱藏 CandidatePanel
        bool anyCandidate = false;
        foreach (bool c in candidates)
            if (c) {anyCandidate = true; break;}
        
        candidatePanel.SetActive(anyCandidate);
    }

    public void ClearCandidates()
    {
        for (int i = 0; i < 9; i++)
        {
            candidates[i] = false;
            candidateTexts[i].text = "";
        }
        candidatePanel.SetActive(false);
    }

    public void RemoveCandidate(int num)
    {
        candidates[num - 1] = false;
        candidateTexts[num - 1].text = "";
    }
}