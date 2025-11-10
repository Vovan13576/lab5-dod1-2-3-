
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;
using System.Xml.Linq;

namespace dod5_1_2_3_
{
    partial class Form1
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
            radioMDN = new RadioButton();
            groupBox1 = new GroupBox();
            RadioNewton = new RadioButton();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBoxA = new TextBox();
            textBoxB = new TextBox();
            textBoxEPS = new TextBox();
            ButtonSolve = new Button();
            groupBox2 = new GroupBox();
            radioNone = new RadioButton();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioEq3 = new RadioButton();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            button1 = new Button();
            button2 = new Button();
            label4 = new Label();
            textBoxRoot = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            textBoxIterations = new TextBox();
            label8 = new Label();
            textBoxKmax = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // radioMDN
            // 
            radioMDN.AutoSize = true;
            radioMDN.Location = new Point(23, 24);
            radioMDN.Name = "radioMDN";
            radioMDN.Size = new Size(56, 21);
            radioMDN.TabIndex = 0;
            radioMDN.TabStop = true;
            radioMDN.Text = "МДН";
            radioMDN.UseVisualStyleBackColor = true;
            radioMDN.CheckedChanged += radioMDN_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioMDN);
            groupBox1.Controls.Add(RadioNewton);
            groupBox1.Location = new Point(33, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(245, 61);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Метод";
            // 
            // RadioNewton
            // 
            RadioNewton.AutoSize = true;
            RadioNewton.Location = new Point(156, 24);
            RadioNewton.Name = "RadioNewton";
            RadioNewton.Size = new Size(66, 21);
            RadioNewton.TabIndex = 2;
            RadioNewton.TabStop = true;
            RadioNewton.Text = "Нютон";
            RadioNewton.UseVisualStyleBackColor = true;
            RadioNewton.CheckedChanged += RadioNewton_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(300, 50);
            label1.Name = "label1";
            label1.Size = new Size(28, 17);
            label1.TabIndex = 3;
            label1.Text = "a =";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(300, 83);
            label2.Name = "label2";
            label2.Size = new Size(29, 17);
            label2.TabIndex = 4;
            label2.Text = "b =";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(300, 120);
            label3.Name = "label3";
            label3.Size = new Size(27, 17);
            label3.TabIndex = 5;
            label3.Text = "ε =";
            // 
            // textBoxA
            // 
            textBoxA.Location = new Point(349, 50);
            textBoxA.Name = "textBoxA";
            textBoxA.Size = new Size(100, 25);
            textBoxA.TabIndex = 6;
            // 
            // textBoxB
            // 
            textBoxB.Location = new Point(349, 81);
            textBoxB.Name = "textBoxB";
            textBoxB.Size = new Size(100, 25);
            textBoxB.TabIndex = 7;
            // 
            // textBoxEPS
            // 
            textBoxEPS.Location = new Point(349, 112);
            textBoxEPS.Name = "textBoxEPS";
            textBoxEPS.Size = new Size(100, 25);
            textBoxEPS.TabIndex = 8;
            // 
            // ButtonSolve
            // 
            ButtonSolve.ForeColor = Color.Green;
            ButtonSolve.Location = new Point(263, 238);
            ButtonSolve.Name = "ButtonSolve";
            ButtonSolve.Size = new Size(89, 25);
            ButtonSolve.TabIndex = 9;
            ButtonSolve.Text = "Обчислити";
            ButtonSolve.UseVisualStyleBackColor = true;
            ButtonSolve.Click += ButtonSolve_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radioNone);
            groupBox2.Controls.Add(radioButton1);
            groupBox2.Controls.Add(radioButton2);
            groupBox2.Controls.Add(radioEq3);
            groupBox2.Location = new Point(33, 103);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 130);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Рівняння";
            // 
            // radioNone
            // 
            radioNone.AutoSize = true;
            radioNone.Location = new Point(6, 104);
            radioNone.Name = "radioNone";
            radioNone.Size = new Size(144, 21);
            radioNone.TabIndex = 16;
            radioNone.TabStop = true;
            radioNone.Text = "Не вибрано жодної";
            radioNone.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(6, 24);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(115, 21);
            radioButton1.TabIndex = 14;
            radioButton1.TabStop = true;
            radioButton1.Text = "f(x) = x³ – x – 2";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(6, 51);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(116, 21);
            radioButton2.TabIndex = 15;
            radioButton2.TabStop = true;
            radioButton2.Text = "f(x) = cos(x) – x";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioEq3
            // 
            radioEq3.AutoSize = true;
            radioEq3.Location = new Point(6, 78);
            radioEq3.Name = "radioEq3";
            radioEq3.Size = new Size(100, 21);
            radioEq3.TabIndex = 13;
            radioEq3.TabStop = true;
            radioEq3.Text = "f(x) = eˣ – 3x";
            radioEq3.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.ForeColor = Color.FromArgb(192, 0, 0);
            button1.Location = new Point(439, 238);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 11;
            button1.Text = "закрити";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.ForeColor = Color.FromArgb(0, 0, 192);
            button2.Location = new Point(358, 238);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 12;
            button2.Text = "Оновити";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(490, 58);
            label4.Name = "label4";
            label4.Size = new Size(73, 17);
            label4.TabIndex = 13;
            label4.Text = "Корінь x*=";
            // 
            // textBoxRoot
            // 
            textBoxRoot.Location = new Point(569, 55);
            textBoxRoot.Name = "textBoxRoot";
            textBoxRoot.ReadOnly = true;
            textBoxRoot.Size = new Size(100, 25);
            textBoxRoot.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(531, 26);
            label5.Name = "label5";
            label5.Size = new Size(72, 17);
            label5.TabIndex = 15;
            label5.Text = "Результати";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(484, 103);
            label6.Name = "label6";
            label6.Size = new Size(79, 17);
            label6.TabIndex = 16;
            label6.Text = "К-ть поділів";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(329, 26);
            label7.Name = "label7";
            label7.Size = new Size(76, 17);
            label7.TabIndex = 17;
            label7.Text = "Вхідні данні";
            // 
            // textBoxIterations
            // 
            textBoxIterations.Location = new Point(569, 103);
            textBoxIterations.Name = "textBoxIterations";
            textBoxIterations.ReadOnly = true;
            textBoxIterations.Size = new Size(100, 25);
            textBoxIterations.TabIndex = 18;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(295, 157);
            label8.Name = "label8";
            label8.Size = new Size(49, 17);
            label8.TabIndex = 19;
            label8.Text = "Kmax=";
            label8.Visible = false;
            // 
            // textBoxKmax
            // 
            textBoxKmax.Location = new Point(349, 149);
            textBoxKmax.Name = "textBoxKmax";
            textBoxKmax.Size = new Size(100, 25);
            textBoxKmax.TabIndex = 20;
            textBoxKmax.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(737, 300);
            Controls.Add(textBoxKmax);
            Controls.Add(label8);
            Controls.Add(textBoxIterations);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textBoxRoot);
            Controls.Add(label4);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox2);
            Controls.Add(ButtonSolve);
            Controls.Add(textBoxEPS);
            Controls.Add(textBoxB);
            Controls.Add(textBoxA);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "Form1";
            Text = "ПВЄ Розв’язання нелінійних рівнянь за МДП та МН. ";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton radioMDN;
        private GroupBox groupBox1;
        private RadioButton RadioNewton;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBoxA;
        private TextBox textBoxB;
        private TextBox textBoxEPS;
        private Button ButtonSolve;
        private GroupBox groupBox2;
        private RadioButton radioEq3;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button button1;
        private Button button2;
        private Label label4;
        private TextBox textBoxRoot;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox textBoxIterations;
        private Label label8;
        private TextBox textBoxKmax;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioNone;
    }
}
