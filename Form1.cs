namespace Level2;

public partial class Form1 : Form
{
    // 中文題庫陣列，索引 0~9 對應題庫編號
    string[] chineseWords = { "健康的", "天氣", "程式", "數據、資料", "決定", "訊息", "友善的", "借入", "連接", "奇怪" };
    // 英文題庫陣列，索引與中文陣列一一對應
    string[] englishWords = { "Healthy", "Weather", "Program", "Data", "Decide", "Message", "Friendly", "Borrow", "Connect", "Strange" };
    // 記錄目前正在考的題目索引，-1 代表還沒出題
    int currentIndex = -1;
    // 隨機產生器，用來抽題目索引
    Random rng = new Random();
    // 記錄累計答對題數
    int correctCount = 0;
    // 記錄累計答錯題數
    int wrongCount = 0;

    public Form1()
    {
        InitializeComponent();

        // 設定初始顯示文字
        label1.Text = "按出題開始";
        textBox1.Text = "";
        label2.Text = "答對：0 題 / 答錯：0 題";

        // 還沒出題前先反白鎖定確認按鈕
        button2.Enabled = false;

        // 補齊按鈕與輸入框事件綁定
        button1.Click -= button1_Click;
        button1.Click += button1_Click;
        button2.Click -= button2_Click;
        button2.Click += button2_Click;
        textBox1.KeyDown -= textBox1_KeyDown;
        textBox1.KeyDown += textBox1_KeyDown;
    }

    private void button1_Click(object sender, EventArgs e)
    {
        // 隨機選一個 0 到陣列長度-1 的索引
        int nextIndex = rng.Next(chineseWords.Length);
        // 避免連續抽到同一題
        if (chineseWords.Length > 1 && nextIndex == currentIndex)
        {
            nextIndex = (nextIndex + 1) % chineseWords.Length;
        }

        // 更新目前題目索引
        currentIndex = nextIndex;
        // 在 label1 顯示中文題目
        label1.Text = chineseWords[currentIndex];
        // 清空輸入框並啟用確認按鈕
        textBox1.Text = "";
        button2.Enabled = true;
        // 焦點移回輸入框方便直接打字
        textBox1.Focus();
    }

    private void button2_Click(object sender, EventArgs e)
    {
        // 還沒出題時先提示
        if (currentIndex < 0)
        {
            label1.Text = "請先按出題";
            return;
        }

        // 去掉前後空白
        string userAnswer = textBox1.Text.Trim();

        // 檢查是否為純英文字母（空白、中文、數字皆擋下且不計分）
        bool isEnglishOnly = userAnswer.Length > 0;
        for (int i = 0; i < userAnswer.Length; i++)
        {
            char c = userAnswer[i];
            if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')))
            {
                isEnglishOnly = false;
                break;
            }
        }

        if (!isEnglishOnly)
        {
            label1.Text = "請輸入英文";
            textBox1.Focus();
            return;
        }

        // 轉小寫做比對
        string lowerAnswer = userAnswer.ToLower();
        string correctAnswer = englishWords[currentIndex].ToLower();

        if (lowerAnswer == correctAnswer)
        {
            correctCount = correctCount + 1;
            label1.Text = "答對了！(≧▽≦)";
        }
        else
        {
            wrongCount = wrongCount + 1;
            label1.Text = "答錯了，答案是 " + englishWords[currentIndex];
        }

        // 更新累計答對與答錯次數
        label2.Text = "答對：" + correctCount + " 題 / 答錯：" + wrongCount + " 題";

        // 答完這題後鎖定確認按鈕，避免重複刷分
        button2.Enabled = false;
    }

    private void textBox1_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            // 避免 Windows 叮一聲提示音
            e.SuppressKeyPress = true;
            if (button2.Enabled)
            {
                button2_Click(sender, e);
            }
        }
    }
}