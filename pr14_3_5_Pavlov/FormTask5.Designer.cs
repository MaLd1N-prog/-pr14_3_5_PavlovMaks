
namespace pr14_3_5_Pavlov
{
    partial class FormTask5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnLoadFirstFile = new System.Windows.Forms.Button();
            this.txtFirstFile = new System.Windows.Forms.TextBox();
            this.btnLoadSecondFile = new System.Windows.Forms.Button();
            this.btnProcess = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.txtSecondFile = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnLoadFirstFile
            // 
            this.btnLoadFirstFile.Location = new System.Drawing.Point(83, 322);
            this.btnLoadFirstFile.Name = "btnLoadFirstFile";
            this.btnLoadFirstFile.Size = new System.Drawing.Size(295, 93);
            this.btnLoadFirstFile.TabIndex = 0;
            this.btnLoadFirstFile.Text = "Загрузить 1 файл";
            this.btnLoadFirstFile.UseVisualStyleBackColor = true;
            this.btnLoadFirstFile.Click += new System.EventHandler(this.btnLoadFirstFile_Click);
            // 
            // txtFirstFile
            // 
            this.txtFirstFile.Location = new System.Drawing.Point(83, 89);
            this.txtFirstFile.Name = "txtFirstFile";
            this.txtFirstFile.Size = new System.Drawing.Size(295, 20);
            this.txtFirstFile.TabIndex = 1;
            this.txtFirstFile.Text = "Загрузка первого файла";
            // 
            // btnLoadSecondFile
            // 
            this.btnLoadSecondFile.Location = new System.Drawing.Point(83, 234);
            this.btnLoadSecondFile.Name = "btnLoadSecondFile";
            this.btnLoadSecondFile.Size = new System.Drawing.Size(295, 66);
            this.btnLoadSecondFile.TabIndex = 2;
            this.btnLoadSecondFile.Text = "Загрузить 2 файл";
            this.btnLoadSecondFile.UseVisualStyleBackColor = true;
            this.btnLoadSecondFile.Click += new System.EventHandler(this.btnLoadSecondFile_Click);
            // 
            // btnProcess
            // 
            this.btnProcess.Location = new System.Drawing.Point(462, 78);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(209, 85);
            this.btnProcess.TabIndex = 3;
            this.btnProcess.Text = "Процесс";
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(462, 193);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(209, 117);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Очистка";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(462, 342);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(209, 73);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Закрыть форму";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(127, 28);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(47, 13);
            this.lblResult.TabIndex = 6;
            this.lblResult.Text = "lblResult";
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(82, 143);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(296, 20);
            this.txtResult.TabIndex = 7;
            this.txtResult.Text = "Для ввода результатов";
            this.txtResult.TextChanged += new System.EventHandler(this.txtResult_TextChanged);
            // 
            // txtSecondFile
            // 
            this.txtSecondFile.Location = new System.Drawing.Point(83, 182);
            this.txtSecondFile.Name = "txtSecondFile";
            this.txtSecondFile.Size = new System.Drawing.Size(295, 20);
            this.txtSecondFile.TabIndex = 8;
            this.txtSecondFile.Text = "Загрузка первого файла";
            // 
            // FormTask5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtSecondFile);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.btnLoadSecondFile);
            this.Controls.Add(this.txtFirstFile);
            this.Controls.Add(this.btnLoadFirstFile);
            this.Name = "FormTask5";
            this.Text = "FormTask5";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLoadFirstFile;
        private System.Windows.Forms.TextBox txtFirstFile;
        private System.Windows.Forms.Button btnLoadSecondFile;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.TextBox txtSecondFile;
    }
}