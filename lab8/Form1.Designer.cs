using System.Drawing;
using System.Windows.Forms;

namespace lab8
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnCheese = new System.Windows.Forms.Button();
            this.btnBacon = new System.Windows.Forms.Button();
            this.btnSauce = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(26, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Декоратор - Бургер";
            // 
            // btnCheese
            btnCheese.Location = new Point(30, 60);
            btnCheese.Name = "btnCheese";
            btnCheese.Size = new Size(160, 30);
            btnCheese.TabIndex = 1;
            btnCheese.Text = "Додати сир";
            btnCheese.UseVisualStyleBackColor = true;
            btnCheese.Click += btnCheese_Click;

            // btnBacon
            btnBacon.Location = new Point(30, 100);
            btnBacon.Name = "btnBacon";
            btnBacon.Size = new Size(160, 30);
            btnBacon.TabIndex = 2;
            btnBacon.Text = "Додати бекон";
            btnBacon.UseVisualStyleBackColor = true;
            btnBacon.Click += btnBacon_Click;

            // btnSauce
            btnSauce.Location = new Point(30, 140);
            btnSauce.Name = "btnSauce";
            btnSauce.Size = new Size(160, 30);
            btnSauce.TabIndex = 3;
            btnSauce.Text = "Додати соус";
            btnSauce.UseVisualStyleBackColor = true;
            btnSauce.Click += btnSauce_Click;

            // btnReset
            btnReset.Location = new Point(30, 180);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(160, 30);
            btnReset.TabIndex = 4;
            btnReset.Text = "Скинути";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 204);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Опис:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 264);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Ціна:";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(26, 221);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.Size = new System.Drawing.Size(301, 31);
            this.txtDescription.TabIndex = 7;
            // 
            // txtCost
            // 
            this.txtCost.Location = new System.Drawing.Point(26, 282);
            this.txtCost.Name = "txtCost";
            this.txtCost.ReadOnly = true;
            this.txtCost.Size = new System.Drawing.Size(129, 20);
            this.txtCost.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 480);
            this.Controls.Add(this.txtCost);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnSauce);
            this.Controls.Add(this.btnBacon);
            this.Controls.Add(this.btnCheese);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лаб 8 - Decorator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Button btnCheese;
        private Button btnBacon;
        private Button btnSauce;
        private Button btnReset;
        private Label label2;
        private Label label3;
        private TextBox txtDescription;
        private TextBox txtCost;
    }
}