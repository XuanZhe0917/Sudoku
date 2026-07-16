# Sudoku

用 Unity 製作的 2D 數獨遊戲，支援難度選擇、筆記模式、提示功能與血量系統。

## 遊戲畫面

![alt text](image.png)

## 功能

- 主選單難度選擇，遊戲中可即時切換難度
- 根據空格數有四種難度：Easy、Normal、Difficult、Expert
- 隨機生成合法數獨題目（Backtracking 演算法）
- 選中格子時 highlight 同行、同列、同宮格、同數字
- 筆記模式：在空格內記錄候選數字
- 提示功能：最多 3 次，隨機填入一個正確答案
- 血量系統：填錯扣血，最多 3 滴血，歸零遊戲結束
- 填入正確數字時自動清除相關格子的候選數字
- 有勝利以及失敗畫面

## 技術

- Unity 6
- C#

## 遊戲流程

1. 在主選單選擇難度
2. 點擊開始遊戲
3. 點擊格子，點擊下方數字填入
4. 填錯扣血，2 秒後自動清空，保留筆記並移除該候選數字
5. 填完所有格子顯示勝利畫面

## 專案結構

```
Assets/
├── Scripts/
│   ├── BoardManager.cs       # 生成盤面、管理格子
│   ├── CellController.cs     # 單格邏輯、顯示、候選數字
│   ├── InputManager.cs       # 玩家輸入、驗證、血量、提示
│   ├── NumberPanel.cs        # 下方數字按鈕
│   ├── SudokuGenerator.cs    # 題目生成演算法
│   └── MainMenuManager.cs    # 主選單難度選擇
├── Scenes/
│   ├── MainMenu.unity
│   └── SampleScene.unity
└── Prefabs/
    ├── Button.prefab         # 數獨格子
    └── NumberButton.prefab   # 數字按鈕
```
