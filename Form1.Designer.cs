namespace Level2;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        label1 = new Label();
        textBox1 = new TextBox();
        button1 = new Button();
        button2 = new Button();
        label2 = new Label();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Microsoft JhengHei UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
        label1.Location = new Point(318, 125);
        label1.Name = "label1";
        label1.Size = new Size(118, 44);
        label1.TabIndex = 0;
        label1.Text = "label1";
        // 
        // textBox1
        // 
        textBox1.Font = new Font("Microsoft JhengHei UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
        textBox1.Location = new Point(262, 200);
        textBox1.Name = "textBox1";
        textBox1.Size = new Size(255, 52);
        textBox1.TabIndex = 1;
        // 
        // button1
        // 
        button1.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
        button1.Location = new Point(239, 289);
        button1.Name = "button1";
        button1.Size = new Size(103, 34);
        button1.TabIndex = 2;
        button1.Text = "出題";
        button1.UseVisualStyleBackColor = true;
        // 
        // button2
        // 
        button2.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
        button2.Location = new Point(431, 289);
        button2.Name = "button2";
        button2.Size = new Size(103, 34);
        button2.TabIndex = 3;
        button2.Text = "送出";
        button2.UseVisualStyleBackColor = true;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
        label2.Location = new Point(42, 28);
        label2.Name = "label2";
        label2.Size = new Size(54, 20);
        label2.TabIndex = 4;
        label2.Text = "label2";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(label2);
        Controls.Add(button2);
        Controls.Add(button1);
        Controls.Add(textBox1);
        Controls.Add(label1);
        Name = "Form1";
        Text = "Form1";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
    private TextBox textBox1;
    private Button button1;
    private Button button2;
    private Label label2;
}
