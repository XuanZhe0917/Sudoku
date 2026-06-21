using UnityEngine;
using UnityEngine.UI;

using TMPro;
// 掛在 Grid 上 讓每個格子知道自己的位置
public class BoardManager : MonoBehaviour
{
    public GameObject cellprefab;

    private CellController [,] cells = new CellController [9, 9];

    private SudokuGenerator generator = new SudokuGenerator();

    public TMP_Dropdown difficultyDropdown;

    void Start()
    {
        int difficulty = PlayerPrefs.GetInt("Difficulty", 0);
        difficultyDropdown.value = difficulty;
        difficultyDropdown.onValueChanged.AddListener(OnDifficultyChanged);

        GenerateBoard();
    }
    void OnDifficultyChanged(int value)
    {
        PlayerPrefs.SetInt("Difficulty", value);

        // 清除舊的格子
        foreach (Transform child in transform)
            Destroy(child.gameObject);
        
        cells = new CellController[9, 9];

        GenerateBoard();
    }
    void GenerateBoard()
    {
        int clues = GetCluesByDifficulty();

        int[,] puzzle = generator.Generate(clues);
        
        int[,] solution = generator.solution; // 取得解答

        InputManager inputManager = FindFirstObjectByType<InputManager>();
        inputManager.SetSolution(solution);
        inputManager.ResetState(); // 重置血量等狀態

        for (int i = 0; i < 81; i++)
        {
            int row = i / 9;
            int col = i % 9;

            GameObject cell = Instantiate(cellprefab, transform);
            CellController controller = cell.GetComponent<CellController>();
            controller.row = row;
            controller.col = col;
            // controller.SetValue(0, false); //預設空格

            int val = puzzle[row, col];
            controller.SetValue(val, val != 0);

            cells[row, col] = controller;
        }

        inputManager.SetCells(cells);

        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (puzzle[r, c] != 0)
                    inputManager.AddInitialCount(puzzle[r, c]);
    }

    int GetCluesByDifficulty()
    {
        int difficulty = PlayerPrefs.GetInt("Difficulty", 1); // 預設普通

        switch (difficulty)
        {
            case 0: return 40;
            case 1: return 35;
            case 2: return 30;
            case 3: return 25; // 17
            default: return 35;
        }
    }
}
