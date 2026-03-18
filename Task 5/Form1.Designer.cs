namespace Task_5
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnTransparency = new System.Windows.Forms.Button();
            this.btnBackColor = new System.Windows.Forms.Button();
            this.btnHello = new System.Windows.Forms.Button();
            this.btnSetOfActions = new System.Windows.Forms.Button();
            this.chkTransparency = new System.Windows.Forms.CheckBox();
            this.chkBackColor = new System.Windows.Forms.CheckBox();
            this.chkHello = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btnTransparency
            // 
            this.btnTransparency.Location = new System.Drawing.Point(24, 30);
            this.btnTransparency.Name = "btnTransparency";
            this.btnTransparency.Size = new System.Drawing.Size(96, 23);
            this.btnTransparency.TabIndex = 0;
            this.btnTransparency.Text = "Прозорість";
            this.btnTransparency.UseVisualStyleBackColor = true;
            this.btnTransparency.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnBackColor
            // 
            this.btnBackColor.Location = new System.Drawing.Point(126, 30);
            this.btnBackColor.Name = "btnBackColor";
            this.btnBackColor.Size = new System.Drawing.Size(96, 23);
            this.btnBackColor.TabIndex = 1;
            this.btnBackColor.Text = "Колір тла";
            this.btnBackColor.UseVisualStyleBackColor = true;
            this.btnBackColor.Click += new System.EventHandler(this.btnBackColor_Click);
            // 
            // btnHello
            // 
            this.btnHello.Location = new System.Drawing.Point(228, 30);
            this.btnHello.Name = "btnHello";
            this.btnHello.Size = new System.Drawing.Size(96, 23);
            this.btnHello.TabIndex = 2;
            this.btnHello.Text = "Hello World";
            this.btnHello.UseVisualStyleBackColor = true;
            this.btnHello.Click += new System.EventHandler(this.btnHello_Click);
            // 
            // btnSetOfActions
            // 
            this.btnSetOfActions.Location = new System.Drawing.Point(24, 59);
            this.btnSetOfActions.Name = "btnSetOfActions";
            this.btnSetOfActions.Size = new System.Drawing.Size(300, 23);
            this.btnSetOfActions.TabIndex = 3;
            this.btnSetOfActions.Text = "Супермегакнопка";
            this.btnSetOfActions.UseVisualStyleBackColor = true;
            this.btnSetOfActions.Click += new System.EventHandler(this.btnSetOfActions_Click);
            // 
            // chkTransparency
            // 
            this.chkTransparency.AutoSize = true;
            this.chkTransparency.Location = new System.Drawing.Point(25, 98);
            this.chkTransparency.Name = "chkTransparency";
            this.chkTransparency.Size = new System.Drawing.Size(103, 20);
            this.chkTransparency.TabIndex = 4;
            this.chkTransparency.Text = "Прозорість";
            this.chkTransparency.UseVisualStyleBackColor = true;
            this.chkTransparency.CheckedChanged += new System.EventHandler(this.chkTransparency_CheckedChanged);
            // 
            // chkBackColor
            // 
            this.chkBackColor.AutoSize = true;
            this.chkBackColor.Location = new System.Drawing.Point(25, 137);
            this.chkBackColor.Name = "chkBackColor";
            this.chkBackColor.Size = new System.Drawing.Size(90, 20);
            this.chkBackColor.TabIndex = 5;
            this.chkBackColor.Text = "Колір тла";
            this.chkBackColor.UseVisualStyleBackColor = true;
            this.chkBackColor.CheckedChanged += new System.EventHandler(this.chkBackColor_CheckedChanged);
            // 
            // chkHello
            // 
            this.chkHello.AutoSize = true;
            this.chkHello.Location = new System.Drawing.Point(24, 176);
            this.chkHello.Name = "chkHello";
            this.chkHello.Size = new System.Drawing.Size(61, 20);
            this.chkHello.TabIndex = 6;
            this.chkHello.Text = "Hello";
            this.chkHello.UseVisualStyleBackColor = true;
            this.chkHello.CheckedChanged += new System.EventHandler(this.chkHello_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(376, 450);
            this.Controls.Add(this.chkHello);
            this.Controls.Add(this.chkBackColor);
            this.Controls.Add(this.chkTransparency);
            this.Controls.Add(this.btnSetOfActions);
            this.Controls.Add(this.btnHello);
            this.Controls.Add(this.btnBackColor);
            this.Controls.Add(this.btnTransparency);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnTransparency;
        private System.Windows.Forms.Button btnBackColor;
        private System.Windows.Forms.Button btnHello;
        private System.Windows.Forms.Button btnSetOfActions;
        private System.Windows.Forms.CheckBox chkTransparency;
        private System.Windows.Forms.CheckBox chkBackColor;
        private System.Windows.Forms.CheckBox chkHello;
    }
}

