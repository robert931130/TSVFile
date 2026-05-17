using System.Drawing;
using System.Windows.Forms;

namespace TSVFile
{
partial class frmAbout
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel tableLayoutPanel;
    private PictureBox logoPictureBox;
    private Label lblProductName;
    private Label lblVersion;
    private Label lblCopyright;
    private Label lblDescription;
    private Button btnOK;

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
        components = new System.ComponentModel.Container();
        tableLayoutPanel = new TableLayoutPanel();
        logoPictureBox = new PictureBox();
        lblProductName = new Label();
        lblVersion = new Label();
        lblCopyright = new Label();
        lblDescription = new Label();
        btnOK = new Button();
        tableLayoutPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)logoPictureBox).BeginInit();
        SuspendLayout();
        // 
        // tableLayoutPanel
        // 
        tableLayoutPanel.ColumnCount = 2;
        tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableLayoutPanel.Controls.Add(logoPictureBox, 0, 0);
        tableLayoutPanel.Controls.Add(lblProductName, 1, 0);
        tableLayoutPanel.Controls.Add(lblVersion, 1, 1);
        tableLayoutPanel.Controls.Add(lblCopyright, 1, 2);
        tableLayoutPanel.Controls.Add(lblDescription, 1, 3);
        tableLayoutPanel.Controls.Add(btnOK, 1, 4);
        tableLayoutPanel.Dock = DockStyle.Fill;
        tableLayoutPanel.Location = new Point(10, 10);
        tableLayoutPanel.Name = "tableLayoutPanel";
        tableLayoutPanel.RowCount = 5;
        tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tableLayoutPanel.Size = new Size(480, 260);
        tableLayoutPanel.TabIndex = 0;
        // 
        // logoPictureBox
        // 
        logoPictureBox.Dock = DockStyle.Fill;
        logoPictureBox.Image = SystemIcons.Information.ToBitmap();
        logoPictureBox.Location = new Point(3, 3);
        logoPictureBox.Name = "logoPictureBox";
        tableLayoutPanel.SetRowSpan(logoPictureBox, 5);
        logoPictureBox.Size = new Size(114, 254);
        logoPictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
        logoPictureBox.TabIndex = 0;
        logoPictureBox.TabStop = false;
        // 
        // lblProductName
        // 
        lblProductName.Dock = DockStyle.Fill;
        lblProductName.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
        lblProductName.Location = new Point(126, 0);
        lblProductName.Margin = new Padding(6, 0, 3, 0);
        lblProductName.Name = "lblProductName";
        lblProductName.Size = new Size(351, 34);
        lblProductName.TabIndex = 1;
        lblProductName.Text = "TSV 資料檔讀取程式";
        lblProductName.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblVersion
        // 
        lblVersion.Dock = DockStyle.Fill;
        lblVersion.Location = new Point(126, 34);
        lblVersion.Margin = new Padding(6, 0, 3, 0);
        lblVersion.Name = "lblVersion";
        lblVersion.Size = new Size(351, 30);
        lblVersion.TabIndex = 2;
        lblVersion.Text = "版本 1.0";
        lblVersion.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblCopyright
        // 
        lblCopyright.Dock = DockStyle.Fill;
        lblCopyright.Location = new Point(126, 64);
        lblCopyright.Margin = new Padding(6, 0, 3, 0);
        lblCopyright.Name = "lblCopyright";
        lblCopyright.Size = new Size(351, 30);
        lblCopyright.TabIndex = 3;
        lblCopyright.Text = "Windows Programming (II)";
        lblCopyright.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblDescription
        // 
        lblDescription.Dock = DockStyle.Fill;
        lblDescription.Location = new Point(126, 94);
        lblDescription.Margin = new Padding(6, 0, 3, 0);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(351, 124);
        lblDescription.TabIndex = 4;
        lblDescription.Text = "讀取 tab 分隔的 WordCards.txt，並將 Word、Phonogram、SoundPath、Explain 顯示於 ListView。";
        // 
        // btnOK
        // 
        btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnOK.DialogResult = DialogResult.OK;
        btnOK.Location = new Point(383, 225);
        btnOK.Name = "btnOK";
        btnOK.Size = new Size(94, 32);
        btnOK.TabIndex = 5;
        btnOK.Text = "確定";
        btnOK.UseVisualStyleBackColor = true;
        btnOK.Click += btnOK_Click;
        // 
        // frmAbout
        // 
        AcceptButton = btnOK;
        AutoScaleDimensions = new SizeF(9F, 19F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(500, 280);
        Controls.Add(tableLayoutPanel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmAbout";
        Padding = new Padding(10);
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "關於 TSVFile";
        tableLayoutPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)logoPictureBox).EndInit();
        ResumeLayout(false);
    }
}
}
