namespace _05LabExer
{
    partial class FrmOpenTextFile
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
            btnOpen = new Button();
            lvShowText = new ListView();
            openFileDialog1 = new OpenFileDialog();
            SuspendLayout();
            // 
            // btnOpen
            // 
            btnOpen.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOpen.Location = new Point(125, 209);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(98, 32);
            btnOpen.TabIndex = 1;
            btnOpen.Text = "Open";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // lvShowText
            // 
            lvShowText.Location = new Point(12, 11);
            lvShowText.Name = "lvShowText";
            lvShowText.Size = new Size(344, 174);
            lvShowText.TabIndex = 2;
            lvShowText.UseCompatibleStateImageBehavior = false;
            lvShowText.View = View.Tile;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // FrmOpenTextFile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(368, 266);
            Controls.Add(lvShowText);
            Controls.Add(btnOpen);
            Name = "FrmOpenTextFile";
            Text = "FrmOpenTextFile";
            ResumeLayout(false);
        }

        #endregion

        private Button btnOpen;
        private ListView lvShowText;
        private OpenFileDialog openFileDialog1;
    }
}