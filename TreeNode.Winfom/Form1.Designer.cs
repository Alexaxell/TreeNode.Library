namespace TreeNode.Winfom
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
            btnLeggi = new Button();
            label1 = new Label();
            txtFilePath = new TextBox();
            treeView = new TreeView();
            SuspendLayout();
            // 
            // btnLeggi
            // 
            btnLeggi.BackColor = Color.Lime;
            btnLeggi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLeggi.Location = new Point(642, 33);
            btnLeggi.Name = "btnLeggi";
            btnLeggi.Size = new Size(119, 64);
            btnLeggi.TabIndex = 0;
            btnLeggi.Text = "LEGGI";
            btnLeggi.UseVisualStyleBackColor = false;
            btnLeggi.Click += btnLeggi_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(30, 53);
            label1.Name = "label1";
            label1.Size = new Size(57, 31);
            label1.TabIndex = 1;
            label1.Text = "FILE";
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(148, 53);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.Size = new Size(465, 27);
            txtFilePath.TabIndex = 2;
            // 
            // treeView
            // 
            treeView.Location = new Point(30, 128);
            treeView.Name = "treeView";
            treeView.Size = new Size(731, 310);
            treeView.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(treeView);
            Controls.Add(txtFilePath);
            Controls.Add(label1);
            Controls.Add(btnLeggi);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLeggi;
        private Label label1;
        private TextBox txtFilePath;
        private TreeView treeView;
    }
}
