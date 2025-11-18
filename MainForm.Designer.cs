namespace RootCalculator
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Label lblEpsilon;
        private System.Windows.Forms.TextBox txtEpsilon;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dataGridViewResults;
        private System.Windows.Forms.Panel panelGraph;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblA = new Label();
            txtA = new TextBox();
            lblB = new Label();
            txtB = new TextBox();
            lblEpsilon = new Label();
            txtEpsilon = new TextBox();
            btnCalculate = new Button();
            btnClear = new Button();
            dataGridViewResults = new DataGridView();
            panelGraph = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResults).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.SlateGray;
            lblTitle.Location = new Point(33, 38);
            lblTitle.Margin = new Padding(5, 0, 5, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(575, 33);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Решение уравнения: (x - 1)² - 2·cos(x) = 0";

            // lblA
            lblA.AutoSize = true;
            lblA.Location = new Point(33, 135);
            lblA.Margin = new Padding(5, 0, 5, 0);
            lblA.Name = "lblA";
            lblA.Size = new Size(190, 25);
            lblA.TabIndex = 1;
            lblA.Text = "Начало интервала (a):";

            // txtA
            txtA.Location = new Point(300, 129);
            txtA.Margin = new Padding(5, 6, 5, 6);
            txtA.Name = "txtA";
            txtA.Size = new Size(164, 31);
            txtA.TabIndex = 2;
            txtA.Text = "0";

            // lblB
            lblB.AutoSize = true;
            lblB.Location = new Point(33, 192);
            lblB.Margin = new Padding(5, 0, 5, 0);
            lblB.Name = "lblB";
            lblB.Size = new Size(182, 25);
            lblB.TabIndex = 3;
            lblB.Text = "Конец интервала (b):";

            // txtB
            txtB.Location = new Point(300, 187);
            txtB.Margin = new Padding(5, 6, 5, 6);
            txtB.Name = "txtB";
            txtB.Size = new Size(164, 31);
            txtB.TabIndex = 4;
            txtB.Text = "3";

            // lblEpsilon
            lblEpsilon.AutoSize = true;
            lblEpsilon.Location = new Point(33, 250);
            lblEpsilon.Margin = new Padding(5, 0, 5, 0);
            lblEpsilon.Name = "lblEpsilon";
            lblEpsilon.Size = new Size(114, 25);
            lblEpsilon.TabIndex = 5;
            lblEpsilon.Text = "Точность (ε):";

            // txtEpsilon
            txtEpsilon.Location = new Point(300, 244);
            txtEpsilon.Margin = new Padding(5, 6, 5, 6);
            txtEpsilon.Name = "txtEpsilon";
            txtEpsilon.Size = new Size(164, 31);
            txtEpsilon.TabIndex = 6;
            txtEpsilon.Text = "0,000001";

            // btnCalculate
            btnCalculate.BackColor = Color.LightGreen;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.ForeColor = SystemColors.ActiveCaptionText;
            btnCalculate.Location = new Point(500, 163);
            btnCalculate.Margin = new Padding(5, 6, 5, 6);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(200, 77);
            btnCalculate.TabIndex = 7;
            btnCalculate.Text = "Найти все корни";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;

            // btnClear
            btnClear.BackColor = Color.LightCoral;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new Point(717, 163);
            btnClear.Margin = new Padding(5, 6, 5, 6);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(133, 77);
            btnClear.TabIndex = 8;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;

            // dataGridViewResults
            dataGridViewResults.AllowUserToAddRows = false;
            dataGridViewResults.AllowUserToDeleteRows = false;
            dataGridViewResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResults.Location = new Point(33, 327);
            dataGridViewResults.Margin = new Padding(5, 6, 5, 6);
            dataGridViewResults.Name = "dataGridViewResults";
            dataGridViewResults.ReadOnly = true;
            dataGridViewResults.RowHeadersWidth = 62;
            dataGridViewResults.Size = new Size(1000, 577);
            dataGridViewResults.TabIndex = 9;

            // panelGraph
            panelGraph.BorderStyle = BorderStyle.FixedSingle;
            panelGraph.Location = new Point(1050, 129);
            panelGraph.Margin = new Padding(5, 6, 5, 6);
            panelGraph.Name = "panelGraph";
            panelGraph.Size = new Size(565, 767);
            panelGraph.TabIndex = 10;

            // MainForm
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1868, 1034);
            Controls.Add(panelGraph);
            Controls.Add(dataGridViewResults);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(txtEpsilon);
            Controls.Add(lblEpsilon);
            Controls.Add(txtB);
            Controls.Add(lblB);
            Controls.Add(txtA);
            Controls.Add(lblA);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            MinimumSize = new Size(1825, 1078);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Калькулятор корней уравнения";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dataGridViewResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}