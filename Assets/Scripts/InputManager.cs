using Unity.VisualScripting;
using UnityEngine;

using TMPro;

using UnityEngine.SceneManagement;

using System.Collections;

using UnityEngine.UI;

// 掛在 Grid上
public class InputManager : MonoBehaviour
{
    private CellController selectedCell = null;

    private int[,] solution;

    private int hearts = 3;
    public TextMeshProUGUI heartsText;

    public GameObject gameOverPanel; // 失敗畫面

    private CellController[,] cells;

    public NumberPanel numberPanel; // 變淺
    private int[] numberCount = new int[10];

    private int hintCount = 3;
    public TextMeshProUGUI hintText; // 顯示剩餘次數

    private bool noteMode = false;
    // public TextMeshProUGUI noteModeText; // 顯示目前模式
    public UnityEngine.UI.Button noteModeButton;

    public GameObject winPanel;

    // 點擊格子時，取消上一個選中的格子，再選中新的格子
    public void SelectCell(CellController cell)
    {
        // 如果上一個選中的格子(selected)不是空的，取消highlight
        if (selectedCell != null){
            selectedCell.SetHighlight(false);
            HighlightRelated(selectedCell, false);
            HighlightSameNumber(selectedCell, false);
        }

        // 把新的格子(cell)設為selectedCell
        selectedCell = cell;

        // 把新的格子highlight
        selectedCell.SetHighlight(true);
        HighlightRelated(selectedCell, true);
        HighlightSameNumber(selectedCell, true);
    }

    // 把數字填入選中的格子，但題目數字不能修改
        // 填入數字後驗證是否正確
    public void InputNumber(int num)
    {
        // 如果沒有選中格子，直接return
        if (selectedCell == null) return;
        
        // 如果是題目數字，不能修改，直接return
        if (selectedCell.IsGiven()) return;

        if (numberCount[num] >= 9) return;

        if (noteMode)
        {
            selectedCell.ToggleCandidate(num);
            return;
        }

        // 填入數字
        selectedCell.SetValue(num, false);

        // 驗證是否正確
        int r = selectedCell.row;
        int c = selectedCell.col;

        if (solution[r, c] != num)
        {
            selectedCell.RemoveCandidate(num); //清除錯誤候選
            
            selectedCell.SetWrong(); // 填錯了，數字變紅色
            
            LoseHeart(); // 扣血

            StartCoroutine(ClearWrongCell(selectedCell));
        }
        else
        {
            selectedCell.ClearCandidates(); // 清空筆記

            RemoveCandidatesInRelated(r, c, num);

            UpdateNumberCount(num);

            HighlightSameNumber(selectedCell, true);

            if (CheckWin())
            {
                // Debug.Log("You Win!");
                winPanel.SetActive(true);
            }
        }
    }

    // 清空選中的格子
    public void ClearCell()
    {
        // 如果沒有選中格子，直接return
        if (selectedCell == null) return;
        
        // 如果是題目數字，不能清空，直接return
        if (selectedCell.IsGiven()) return;

        // 清空格子（填入0）
        selectedCell.SetValue(0, false);
    }

    public void SetSolution(int[,] sol)
    {
        solution = sol;
    }

    // 血量系統
    public void LoseHeart()
    {
        hearts--;
        // Debug.Log($"剩餘血量: {hearts}");
        heartsText.text = "HP: " + hearts;

        if (hearts <= 0)
        {
            // Debug.Log("遊戲結束");
            gameOverPanel.SetActive(true);
        }
    }
    
    // 清除錯誤
    IEnumerator ClearWrongCell(CellController cell)
    {
        cell.candidatePanel.SetActive(false); // 隱藏候選

        yield return new WaitForSeconds(2f);
        cell.SetValue(0, false); // 清空大數字

        cell.candidatePanel.SetActive(true); // 重新顯示候選
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 讓 BoardManager 把 cells 傳給 InputManager，
        // 這樣 InputManager 才能用 CheckWin 去檢查每個格子的值
    public void SetCells(CellController[,] c)
    {
        cells = c;
    }

    private bool CheckWin()
    {
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (cells[r, c].GetValue() != solution[r, c])
                    return false;
        return true;
    }

    private void UpdateNumberCount(int num)
    {
        numberCount[num]++;
        if (numberCount[num] >= 9)
        {
            numberPanel.DisableButton(num);
        }

        Debug.Log($"數字 {num} 目前有 {numberCount[num]} 個");
    }

    public void AddInitialCount(int num)
    {
        numberCount[num]++;
        if (numberCount[num] >= 9)
            numberPanel.DisableButton(num);
    }

    private void HighlightRelated(CellController cell, bool on)
    {
        if (cells == null) return;

        int row = cell.row;
        int col = cell.col;

        // 同列
        for (int r = 0; r < 9; r++)
            if (cells[r, col] != null)
                cells[r, col].SetRelatedHighlight(on);
        
        // 同行
        for (int c = 0; c < 9; c++)
            if (cells[row, c] != null)
                cells[row, c].SetRelatedHighlight(on);
        
        // 同宮格
        int br = (row / 3) * 3;
        int bc = (col / 3) * 3;
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if (cells[br + i, bc + j] != null)
                    cells[br + i, bc + j].SetRelatedHighlight(on);
    }

    private void HighlightSameNumber(CellController cell, bool on)
    {
        int val = cell.GetValue();
        if (val == 0) return;

        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (cells[r, c] != null && cells[r, c].GetValue() == val)
                    cells[r, c].SetSameNumberHightlight(on);
    }

    public void ResetState()
    {
        hearts = 3;
        heartsText.text = "HP:3";
        numberCount = new int[10];
        selectedCell = null;
        gameOverPanel.SetActive(false);
        numberPanel.EnableAllButtons();

        hintCount = 3;
        hintText.text = "Hint:3";
    }

    public void Hint()
    {
        if (hintCount <= 0) return;

        // 收集所有空格
        System.Collections.Generic.List<(int, int)> emptyCells = new();
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (cells[r, c].GetValue() == 0)
                    emptyCells.Add((r, c));

        if (emptyCells.Count == 0) return;

        // 隨機選一個
        int idx = Random.Range(0, emptyCells.Count);
        var (row, col) = emptyCells[idx];

        int ans = solution[row, col];
        cells[row, col].SetValue(ans, true, true);
        
        cells[row, col].ClearCandidates();

        RemoveCandidatesInRelated(row, col, ans);

        UpdateNumberCount(ans);
        hintCount--;
        hintText.text = "Hint:" + hintCount;
    }

    public void ToggleNoteMode()
    {
        noteMode = !noteMode;
        // noteModeText.text = noteMode ? "note:ON" : "note:OFF";
        noteModeButton.GetComponent<Image>().color = noteMode ? new Color(0.5f, 0.9f, 0.4f) : Color.white;
    }

    private void RemoveCandidatesInRelated(int row, int col, int num)
    {
        for (int r = 0; r < 9; r++)
            cells[r, col].RemoveCandidate(num);

        for (int c = 0; c < 9; c++)
            cells[row, c].RemoveCandidate(num);

        int br = (row / 3) * 3;
        int bc = (col / 3) * 3;
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                cells[br + i, bc + j].RemoveCandidate(num);
    }
}