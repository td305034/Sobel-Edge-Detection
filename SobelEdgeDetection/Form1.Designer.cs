using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SobelEdgeDetection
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
            this.CppBox = new System.Windows.Forms.CheckBox();
            this.AsemblerBox = new System.Windows.Forms.CheckBox();
            this.RunButton = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.graphButton = new System.Windows.Forms.Button();
            this.chooseButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // CppBox
            // 
            this.CppBox.AutoSize = true;
            this.CppBox.Location = new System.Drawing.Point(522, 609);
            this.CppBox.Name = "CppBox";
            this.CppBox.Size = new System.Drawing.Size(45, 17);
            this.CppBox.TabIndex = 0;
            this.CppBox.Text = "Cpp";
            this.CppBox.UseVisualStyleBackColor = true;
            this.CppBox.Click += new System.EventHandler(this.CppBoxChanged);
            // 
            // AsemblerBox
            // 
            this.AsemblerBox.AutoSize = true;
            this.AsemblerBox.Location = new System.Drawing.Point(522, 586);
            this.AsemblerBox.Name = "AsemblerBox";
            this.AsemblerBox.Size = new System.Drawing.Size(69, 17);
            this.AsemblerBox.TabIndex = 1;
            this.AsemblerBox.Text = "Asembler";
            this.AsemblerBox.UseVisualStyleBackColor = true;
            this.AsemblerBox.Click += new System.EventHandler(this.AsemblerBoxChanged);
            // 
            // RunButton
            // 
            this.RunButton.Location = new System.Drawing.Point(614, 610);
            this.RunButton.Name = "RunButton";
            this.RunButton.Size = new System.Drawing.Size(130, 33);
            this.RunButton.TabIndex = 2;
            this.RunButton.Text = "Run algorithm";
            this.RunButton.UseVisualStyleBackColor = true;
            this.RunButton.Click += new System.EventHandler(this.RunButtonClick);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "1",
            "2",
            "4",
            "8",
            "16",
            "32",
            "64"});
            this.comboBox1.Location = new System.Drawing.Point(522, 559);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(69, 21);
            this.comboBox1.TabIndex = 3;
            this.comboBox1.Text = "Threads";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(12, 55);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(555, 387);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Location = new System.Drawing.Point(736, 55);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(568, 387);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 5;
            this.pictureBox2.TabStop = false;
            // 
            // graphButton
            // 
            this.graphButton.Location = new System.Drawing.Point(765, 610);
            this.graphButton.Name = "graphButton";
            this.graphButton.Size = new System.Drawing.Size(147, 33);
            this.graphButton.TabIndex = 7;
            this.graphButton.Text = "Show measurement graph";
            this.graphButton.UseVisualStyleBackColor = true;
            this.graphButton.Click += new System.EventHandler(this.graphButton_Click);
            // 
            // chooseButton
            // 
            this.chooseButton.Location = new System.Drawing.Point(13, 13);
            this.chooseButton.Name = "chooseButton";
            this.chooseButton.Size = new System.Drawing.Size(205, 36);
            this.chooseButton.TabIndex = 8;
            this.chooseButton.Text = "Choose bmp file";
            this.chooseButton.UseVisualStyleBackColor = true;
            this.chooseButton.Click += new System.EventHandler(this.chooseButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1338, 720);
            this.Controls.Add(this.chooseButton);
            this.Controls.Add(this.graphButton);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.RunButton);
            this.Controls.Add(this.AsemblerBox);
            this.Controls.Add(this.CppBox);
            this.Name = "Form1";
            this.Text = "Sobel Edge Detection";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox CppBox;
        private System.Windows.Forms.CheckBox AsemblerBox;
        private System.Windows.Forms.Button RunButton;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private Button graphButton;
        private Button chooseButton;
    }
    
}

