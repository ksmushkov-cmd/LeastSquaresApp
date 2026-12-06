namespace LeastSquaresApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuRandomData;
        private System.Windows.Forms.ToolStripMenuItem menuLoadExcel;
        private System.Windows.Forms.ToolStripMenuItem menuLoadGoogle;
        private System.Windows.Forms.ToolStripMenuItem menuClear;
        private System.Windows.Forms.ToolStripMenuItem menuCalculate;
        private System.Windows.Forms.ToolStripMenuItem menuExit;

        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.GroupBox grpApprox;
        private System.Windows.Forms.RadioButton rbLinear;
        private System.Windows.Forms.RadioButton rbQuadratic;
        private System.Windows.Forms.GroupBox grpPredict;
        private System.Windows.Forms.TextBox txtPredictX;
        private System.Windows.Forms.Label lblPredictX;
        private System.Windows.Forms.RichTextBox rtbResult;
        private System.Windows.Forms.PictureBox pictureBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRandomData = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoadExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoadGoogle = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCalculate = new System.Windows.Forms.ToolStripMenuItem();
            this.menuClear = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();

            this.dgvData = new System.Windows.Forms.DataGridView();
            this.grpApprox = new System.Windows.Forms.GroupBox();
            this.rbLinear = new System.Windows.Forms.RadioButton();
            this.rbQuadratic = new System.Windows.Forms.RadioButton();
            this.grpPredict = new System.Windows.Forms.GroupBox();
            this.txtPredictX = new System.Windows.Forms.TextBox();
            this.lblPredictX = new System.Windows.Forms.Label();
            this.rtbResult = new System.Windows.Forms.RichTextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();

            // === MenuStrip ===
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuFile, this.menuCalculate, this.menuClear });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(1100, 24);

            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuRandomData, this.menuLoadExcel, this.menuLoadGoogle, this.menuExit });
            this.menuFile.Text = "Файл";

            this.menuRandomData.Text = "Сгенерировать данные";
            this.menuRandomData.Click += new System.EventHandler(this.menuRandomData_Click);

            this.menuLoadExcel.Text = "Загрузить из Excel (.xlsx)";
            this.menuLoadExcel.Click += new System.EventHandler(this.menuLoadExcel_Click);

            this.menuLoadGoogle.Text = "Загрузить из Google Table (CSV)";
            this.menuLoadGoogle.Click += new System.EventHandler(this.menuLoadGoogle_Click);

            this.menuExit.Text = "Выход";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);

            this.menuCalculate.Text = "Рассчитать";
            this.menuCalculate.Click += new System.EventHandler(this.menuCalculate_Click);

            this.menuClear.Text = "Очистить";
            this.menuClear.Click += new System.EventHandler(this.menuClear_Click);

            // === DataGridView ===
            this.dgvData.Location = new System.Drawing.Point(12, 40);
            this.dgvData.Size = new System.Drawing.Size(300, 400);
            this.dgvData.AllowUserToAddRows = true;
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // === GroupBox (Выбор метода) ===
            this.grpApprox.Location = new System.Drawing.Point(12, 450);
            this.grpApprox.Size = new System.Drawing.Size(300, 60);
            this.grpApprox.Text = "Тип аппроксимации";

            this.rbLinear.AutoSize = true;
            this.rbLinear.Location = new System.Drawing.Point(10, 25);
            this.rbLinear.Text = "Линейная (n=1)";
            this.rbLinear.Checked = true;

            this.rbQuadratic.AutoSize = true;
            this.rbQuadratic.Location = new System.Drawing.Point(140, 25);
            this.rbQuadratic.Text = "Квадратичная (n=2)";

            this.grpApprox.Controls.Add(this.rbLinear);
            this.grpApprox.Controls.Add(this.rbQuadratic);

            // === GroupBox (Xn) ===
            this.grpPredict.Location = new System.Drawing.Point(12, 520);
            this.grpPredict.Size = new System.Drawing.Size(300, 60);
            this.grpPredict.Text = "Предсказание Xn";

            this.lblPredictX.AutoSize = true;
            this.lblPredictX.Location = new System.Drawing.Point(10, 28);
            this.lblPredictX.Text = "Xn =";

            this.txtPredictX.Location = new System.Drawing.Point(50, 25);
            this.txtPredictX.Size = new System.Drawing.Size(100, 22);

            this.grpPredict.Controls.Add(this.lblPredictX);
            this.grpPredict.Controls.Add(this.txtPredictX);

            // === RichTextBox (Результаты) ===
            this.rtbResult.Location = new System.Drawing.Point(12, 590);
            this.rtbResult.Size = new System.Drawing.Size(300, 150);
            this.rtbResult.ReadOnly = true;
            this.rtbResult.Font = new System.Drawing.Font("Consolas", 9F);

            // === PictureBox (График) ===
            this.pictureBox1.Location = new System.Drawing.Point(330, 40);
            this.pictureBox1.Size = new System.Drawing.Size(750, 700);
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // === Form1 ===
            this.ClientSize = new System.Drawing.Size(1100, 750);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.dgvData);
            this.Controls.Add(this.grpApprox);
            this.Controls.Add(this.grpPredict);
            this.Controls.Add(this.rtbResult);
            this.Controls.Add(this.pictureBox1);
            this.MainMenuStrip = this.menuStrip1;
            this.Text = "Лабораторная работа №3 — Метод наименьших квадратов";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }
    }
}