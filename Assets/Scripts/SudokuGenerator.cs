using UnityEngine;
// 負責產生合法的數獨題目
public class SudokuGenerator
{
    private int[,] board = new int[9, 9];

    public int[,] solution = new int[9, 9];
    
    // 負責產生合法的數獨題目
    public int[,] Generate(int clues = 30)
    {
        // 先產生一個完整的合法數獨解
        // 再隨機挖掉一些格子變成題目
        board = new int[9, 9];
        // 呼叫 Solve 把 board 填滿
        Solve(board);
        // 存取解答
            // solution = board 是參考複製，不是值複製。
                // solution 和 board 指向同一個陣列，之後 RemoveCells 挖空 board 的時候，solution 也會跟著被挖空
        solution = (int[,])board.Clone();
        // 呼叫 RemoveCells 挖空格子
        RemoveCells(clues);

        return board;
    }

    // 用 Backtracking 把 9x9 陣列填滿合法的數字
    private bool Solve(int[,] b)
    {
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (b[r, c] == 0)
                {
                    // 取得 1~9 的隨機順序陣列
                    int[] nums = ShuffledNumbers();

                    foreach (int num in nums)
                    {
                        // 判斷 num 放在 (r,c) 是否合法
                        if (Isvalid(b, r, c, num))
                        {
                            // 填入數字
                            b[r, c] = num;
                            // 遞迴，如果成功回傳true
                            if (Solve(b)) return true;

                            // 回溯，失敗清空
                            b[r, c] = 0;
                        }
                    }
                    return false;
                }
            }
        }
        return true;
    }

    // 從已填滿的盤面隨機挖空格子，clues 是保留幾個數字
    private void RemoveCells(int clues)
    {
        // 計算要挖掉幾個
        int toRemove = 81 - clues;

        while (toRemove > 0)
        {
            // 隨機選一個位置
            int r = Random.Range(0, 9);
            int c = Random.Range(0, 9);

            // 如果這格不是空的才挖
            if (board[r, c] != 0)
            {
                board[r, c] = 0;
                toRemove--;
            }
        }
    }

    // 判斷數字 num 放在 (r, c) 位置是否合法
    private bool Isvalid(int[,] b, int r, int c, int num)
    {
        // 檢查同一列和同一行
        for (int i = 0; i < 9; i++)
        {
            if (b[i, c] == num || b[r, i] == num) return false;
        }

        // 計算宮格左上角座標
            // 不管你在宮格內哪個位置，除以 3 取整數就能得到宮格的編號，再乘以 3 就是左上角座標
        int br = (r / 3) * 3;
        int bc = (c / 3) * 3;

        // 檢查 3x3 宮格
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if (b[br + i, bc + j] == num) return false;

        return true;
    }

    // 回傳一個 1~9 隨機打亂順序的陣列
        // 如果每次都按照 1~9 的固定順序填，每次產生的題目都會一樣
    private int[] ShuffledNumbers()
    {
        int[] nums = {1, 2, 3, 4, 5, 6, 7, 8, 9};
        // 用 Fisher-Yates 洗牌演算法打亂
        for (int i = 8; i > 0; i--)
        {
            // 從 0 到 i 之間隨機取一個 index 可以跟自己交換
            int j = Random.Range(0, i + 1);
            // 交換 nums[i] 和 nums[j]
            (nums[i], nums[j]) = (nums[j], nums[i]);
        }

        return nums;
    }
}
