// 定義專案的命名空間為 Level2
namespace Level2;

// 宣告 Form1 類別（partial 代表程式碼可分散在 Form1.cs 與 Form1.Designer.cs），繼承自 Windows Forms 的 Form 視窗類別
public partial class Form1 : Form
// Form1 類別開始
{
    // 中文題庫陣列，索引 0~9 對應題庫編號
    string[] chineseWords = { "健康的", "天氣", "程式", "數據、資料", "決定", "訊息", "友善的", "借入", "連接", "奇怪" };
    // 英文題庫陣列，索引與中文陣列一一對應
    string[] englishWords = { "Healthy", "Weather", "Program", "Data", "Decide", "Message", "Friendly", "Borrow", "Connect", "Strange" };
    // 記錄目前正在考的題目索引，-1 代表還沒出題
    int currentIndex = -1;
    // 隨機產生器，用來抽題目索引
    Random rng = new Random();
    // 記錄累計答對題數，初始值為 0
    int correctCount = 0;
    // 記錄累計答錯題數，初始值為 0
    int wrongCount = 0;

    // Form1 的建構子，視窗建立時會自動執行一次
    public Form1()
    // 建構子開始
    {
        // 初始化設計工具裡拉好的所有控制項
        InitializeComponent();

        // 設定 label1 的初始顯示文字
        label1.Text = "按出題開始";
        // 清空 textBox1 輸入框
        textBox1.Text = "";
        // 設定 label2 的初始答對與答錯顯示文字
        label2.Text = "答對：0 題 / 答錯：0 題";

        // 還沒出題前先反白鎖定確認按鈕，避免誤按
        button2.Enabled = false;

        // 先解除 button1 的 Click 事件綁定，防止重複訂閱造成執行兩次
        button1.Click -= button1_Click;
        // 綁定 button1 的 Click 事件到 button1_Click 方法
        button1.Click += button1_Click;
        // 先解除 button2 的 Click 事件綁定，防止重複訂閱
        button2.Click -= button2_Click;
        // 綁定 button2 的 Click 事件到 button2_Click 方法
        button2.Click += button2_Click;
        // 先解除 textBox1 的 KeyDown 事件綁定，防止重複訂閱
        textBox1.KeyDown -= textBox1_KeyDown;
        // 綁定 textBox1 的 KeyDown 事件到 textBox1_KeyDown 方法（用來偵測 Enter 鍵）
        textBox1.KeyDown += textBox1_KeyDown;
        // 建構子結束
    }

    // 「出題」按鈕 (button1) 被點擊時觸發的事件
    private void button1_Click(object sender, EventArgs e)
    // button1_Click 方法開始
    {
        // 隨機選一個 0 到陣列長度減 1 之間的索引
        int nextIndex = rng.Next(chineseWords.Length);
        // 如果題庫超過 1 題，且抽到的索引跟上一題相同
        if (chineseWords.Length > 1 && nextIndex == currentIndex)
        // if 區塊開始
        {
            // 把索引往後移一題，並用取餘數 (%) 確保超過最後一題時回到 0
            nextIndex = (nextIndex + 1) % chineseWords.Length;
            // if 區塊結束
        }

        // 更新目前正在考的題目索引
        currentIndex = nextIndex;
        // 在 label1 顯示對應索引的中文題目
        label1.Text = chineseWords[currentIndex];
        // 清空輸入框，準備讓使用者輸入新答案
        textBox1.Text = "";
        // 啟用「確認」按鈕，讓使用者可以送出答案
        button2.Enabled = true;
        // 將游標焦點移回輸入框，方便使用者直接打字
        textBox1.Focus();
        // button1_Click 方法結束
    }

    // 「確認」按鈕 (button2) 被點擊時觸發的事件
    private void button2_Click(object sender, EventArgs e)
    // button2_Click 方法開始
    {
        // 如果 currentIndex 小於 0，代表還沒按過出題
        if (currentIndex < 0)
        // if 區塊開始
        {
            // 在 label1 提示使用者先按出題
            label1.Text = "請先按出題";
            // 提早結束這個方法，不往下執行
            return;
            // if 區塊結束
        }

        // 取得輸入框文字並去掉前後多餘的空白
        string userAnswer = textBox1.Text.Trim();

        // 宣告布林變數，若字串長度大於 0 先假設全部都是英文
        bool isEnglishOnly = userAnswer.Length > 0;
        // 用 for 迴圈從第 0 個字元檢查到最後一個字元
        for (int i = 0; i < userAnswer.Length; i++)
        // for 迴圈開始
        {
            // 取出目前索引 i 位置的字元
            char c = userAnswer[i];
            // 如果這個字元不在 A~Z 也不在 a~z 的範圍內
            if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')))
            // if 區塊開始
            {
                // 標記為不是純英文
                isEnglishOnly = false;
                // 已經確定有非英文字元，直接跳出迴圈
                break;
                // if 區塊結束
            }
            // for 迴圈結束
        }

        // 如果不是純英文（包含空白、中文、數字或符號）
        if (!isEnglishOnly)
        // if 區塊開始
        {
            // 在 label1 顯示提示訊息，不計入答對或答錯
            label1.Text = "請輸入英文";
            // 把焦點移回輸入框方便重新輸入
            textBox1.Focus();
            // 提早結束這個方法
            return;
            // if 區塊結束
        }

        // 將使用者輸入的答案轉成小寫，忽略大小寫差異
        string lowerAnswer = userAnswer.ToLower();
        // 將題庫裡的正確英文答案轉成小寫
        string correctAnswer = englishWords[currentIndex].ToLower();

        // 判斷使用者答案是否與正確答案完全相同
        if (lowerAnswer == correctAnswer)
        // 答對區塊開始
        {
            // 累計答對題數加 1
            correctCount = correctCount + 1;
            // 在 label1 顯示答對訊息
            label1.Text = "答對了！(≧▽≦)";
            // 答對區塊結束
        }
        // 否則（答案不相同）
        else
        // 答錯區塊開始
        {
            // 累計答錯題數加 1
            wrongCount = wrongCount + 1;
            // 在 label1 顯示答錯並提示正確單字
            label1.Text = "答錯了，答案是 " + englishWords[currentIndex];
            // 答錯區塊結束
        }

        // 更新 label2 上的累計答對與答錯題數
        label2.Text = "答對：" + correctCount + " 題 / 答錯：" + wrongCount + " 題";

        // 答完這題後鎖定確認按鈕，避免重複刷分
        button2.Enabled = false;
        // button2_Click 方法結束
    }

    // 在 textBox1 按下鍵盤按鍵時觸發的事件
    private void textBox1_KeyDown(object sender, KeyEventArgs e)
    // textBox1_KeyDown 方法開始
    {
        // 如果按下的是 Enter 鍵
        if (e.KeyCode == Keys.Enter)
        // if 區塊開始
        {
            // 抑制按鍵事件，避免 Windows 單行輸入框發出「叮」的提示音
            e.SuppressKeyPress = true;
            // 如果確認按鈕目前是可點擊狀態（Enabled 為 true）
            if (button2.Enabled)
            // if 區塊開始
            {
                // 直接呼叫 button2_Click 執行檢查答案的邏輯
                button2_Click(sender, e);
                // if 區塊結束
            }
            // if 區塊結束
        }
        // textBox1_KeyDown 方法結束
    }
    // Form1 類別結束
}