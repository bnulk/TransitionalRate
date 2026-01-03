namespace TransitionalRate
{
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
            OK = new Button();
            result = new RichTextBox();
            SuspendLayout();
            // 
            // OK
            // 
            OK.Location = new Point(26, 24);
            OK.Name = "OK";
            OK.Size = new Size(146, 54);
            OK.TabIndex = 0;
            OK.Text = "给出高斯输出文件路径";
            OK.UseVisualStyleBackColor = true;
            OK.Click += OK_Click;
            // 
            // result
            // 
            result.Location = new Point(26, 105);
            result.Name = "result";
            result.Size = new Size(999, 541);
            result.TabIndex = 1;
            result.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1155, 676);
            Controls.Add(result);
            Controls.Add(OK);
            Name = "Form1";
            Text = "简单计算跃迁速率";
            ResumeLayout(false);
        }

        #endregion

        private Button OK;
        private RichTextBox result;
    }
}
