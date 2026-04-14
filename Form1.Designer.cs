namespace CodeGraphAIOps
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnScanZip = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnScanUrl = new System.Windows.Forms.Button();
            this.txtGithubUrl = new System.Windows.Forms.TextBox();
            this.lstFiles = new System.Windows.Forms.ListBox();
            this.btnAIOptimize = new System.Windows.Forms.Button();
            this.grpGraphView = new System.Windows.Forms.GroupBox();
            this.pnlGraph = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.grpGraphView.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.pnlSidebar, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpGraphView, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1182, 653);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Controls.Add(this.label1);
            this.pnlSidebar.Controls.Add(this.tabControl1);
            this.pnlSidebar.Controls.Add(this.lstFiles);
            this.pnlSidebar.Controls.Add(this.btnAIOptimize);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSidebar.Location = new System.Drawing.Point(3, 3);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(10);
            this.pnlSidebar.Size = new System.Drawing.Size(294, 647);
            this.pnlSidebar.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(10, 110);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(211, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "Danh sách file đã băm:";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl1.Location = new System.Drawing.Point(10, 10);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(274, 100);
            this.tabControl1.TabIndex = 5;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnScanZip);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(266, 71);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Quét File ZIP";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnScanZip
            // 
            this.btnScanZip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnScanZip.Location = new System.Drawing.Point(3, 3);
            this.btnScanZip.Name = "btnScanZip";
            this.btnScanZip.Size = new System.Drawing.Size(260, 65);
            this.btnScanZip.TabIndex = 0;
            this.btnScanZip.Text = "Chọn & Quét file .zip";
            this.btnScanZip.UseVisualStyleBackColor = true;
            this.btnScanZip.Click += new System.EventHandler(this.btnScanZip_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnScanUrl);
            this.tabPage2.Controls.Add(this.txtGithubUrl);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(266, 71);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Quét Link GitHub";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnScanUrl
            // 
            this.btnScanUrl.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnScanUrl.Location = new System.Drawing.Point(3, 44);
            this.btnScanUrl.Name = "btnScanUrl";
            this.btnScanUrl.Size = new System.Drawing.Size(260, 24);
            this.btnScanUrl.TabIndex = 1;
            this.btnScanUrl.Text = "Quét Url";
            this.btnScanUrl.UseVisualStyleBackColor = true;
            this.btnScanUrl.Click += new System.EventHandler(this.btnScanUrl_Click);
            // 
            // txtGithubUrl
            // 
            this.txtGithubUrl.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtGithubUrl.Location = new System.Drawing.Point(3, 3);
            this.txtGithubUrl.Multiline = true;
            this.txtGithubUrl.Name = "txtGithubUrl";
            this.txtGithubUrl.Size = new System.Drawing.Size(260, 44);
            this.txtGithubUrl.TabIndex = 0;
            // 
            // lstFiles
            // 
            this.lstFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstFiles.FormattingEnabled = true;
            this.lstFiles.HorizontalScrollbar = true;
            this.lstFiles.ItemHeight = 16;
            this.lstFiles.Location = new System.Drawing.Point(10, 10);
            this.lstFiles.Name = "lstFiles";
            this.lstFiles.Size = new System.Drawing.Size(274, 577);
            this.lstFiles.TabIndex = 4;
            // 
            // btnAIOptimize
            // 
            this.btnAIOptimize.BackColor = System.Drawing.Color.LightGreen;
            this.btnAIOptimize.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnAIOptimize.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAIOptimize.Location = new System.Drawing.Point(10, 587);
            this.btnAIOptimize.Name = "btnAIOptimize";
            this.btnAIOptimize.Size = new System.Drawing.Size(274, 50);
            this.btnAIOptimize.TabIndex = 3;
            this.btnAIOptimize.Text = "AI Tối Ưu";
            this.btnAIOptimize.UseVisualStyleBackColor = false;
            this.btnAIOptimize.Click += new System.EventHandler(this.btnAIToiUu_Click);
            // 
            // grpGraphView
            // 
            this.grpGraphView.Controls.Add(this.pnlGraph);
            this.grpGraphView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGraphView.Location = new System.Drawing.Point(303, 3);
            this.grpGraphView.Name = "grpGraphView";
            this.grpGraphView.Size = new System.Drawing.Size(876, 647);
            this.grpGraphView.TabIndex = 1;
            this.grpGraphView.TabStop = false;
            this.grpGraphView.Text = "Sơ đồ cấu trúc Codebase (Graph Visualization)";
            // 
            // pnlGraph
            // 
            this.pnlGraph.BackColor = System.Drawing.Color.GhostWhite;
            this.pnlGraph.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGraph.Location = new System.Drawing.Point(3, 18);
            this.pnlGraph.Name = "pnlGraph";
            this.pnlGraph.Size = new System.Drawing.Size(870, 626);
            this.pnlGraph.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 653);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CodeGraph AI System - Công cụ Phân tích Kiến trúc";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.grpGraphView.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnAIOptimize;
        private System.Windows.Forms.ListBox lstFiles;
        private System.Windows.Forms.GroupBox grpGraphView;
        private System.Windows.Forms.Panel pnlGraph;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnScanZip;
        private System.Windows.Forms.Button btnScanUrl;
        private System.Windows.Forms.TextBox txtGithubUrl;
    }
}

