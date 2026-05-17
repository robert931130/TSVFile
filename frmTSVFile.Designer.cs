using System.Drawing;
using System.Windows.Forms;

namespace TSVFile
{
partial class frmTSVFile
{
    private System.ComponentModel.IContainer components = null;
    private MenuStrip mnsWord;
    private ToolStripMenuItem tsmiFile;
    private ToolStripMenuItem tsmiOpen;
    private ToolStripSeparator toolStripSeparator1;
    private ToolStripMenuItem tsmiExit;
    private ToolStripMenuItem tsmiHelp;
    private ToolStripMenuItem tsmiAbout;
    private ListView lvwWord;
    private ColumnHeader colWord;
    private ColumnHeader colPhonogram;
    private ColumnHeader colSoundPath;
    private ColumnHeader colExplain;
    private StatusStrip ssrWord;
    private ToolStripStatusLabel tsslMessage;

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
        mnsWord = new MenuStrip();
        tsmiFile = new ToolStripMenuItem();
        tsmiOpen = new ToolStripMenuItem();
        toolStripSeparator1 = new ToolStripSeparator();
        tsmiExit = new ToolStripMenuItem();
        tsmiHelp = new ToolStripMenuItem();
        tsmiAbout = new ToolStripMenuItem();
        lvwWord = new ListView();
        colWord = new ColumnHeader();
        colPhonogram = new ColumnHeader();
        colSoundPath = new ColumnHeader();
        colExplain = new ColumnHeader();
        ssrWord = new StatusStrip();
        tsslMessage = new ToolStripStatusLabel();
        mnsWord.SuspendLayout();
        ssrWord.SuspendLayout();
        SuspendLayout();
        // 
        // mnsWord
        // 
        mnsWord.ImageScalingSize = new Size(20, 20);
        mnsWord.Items.AddRange(new ToolStripItem[] { tsmiFile, tsmiHelp });
        mnsWord.Location = new Point(0, 0);
        mnsWord.Name = "mnsWord";
        mnsWord.Size = new Size(1000, 28);
        mnsWord.TabIndex = 0;
        mnsWord.Text = "mnsWord";
        // 
        // tsmiFile
        // 
        tsmiFile.DropDownItems.AddRange(new ToolStripItem[] { tsmiOpen, toolStripSeparator1, tsmiExit });
        tsmiFile.Name = "tsmiFile";
        tsmiFile.Size = new Size(53, 24);
        tsmiFile.Text = "檔案";
        // 
        // tsmiOpen
        // 
        tsmiOpen.Name = "tsmiOpen";
        tsmiOpen.ShortcutKeys = Keys.Control | Keys.O;
        tsmiOpen.Size = new Size(224, 26);
        tsmiOpen.Text = "開啟";
        tsmiOpen.Click += tsmiOpen_Click;
        // 
        // toolStripSeparator1
        // 
        toolStripSeparator1.Name = "toolStripSeparator1";
        toolStripSeparator1.Size = new Size(221, 6);
        // 
        // tsmiExit
        // 
        tsmiExit.Name = "tsmiExit";
        tsmiExit.Size = new Size(224, 26);
        tsmiExit.Text = "結束";
        tsmiExit.Click += tsmiExit_Click;
        // 
        // tsmiHelp
        // 
        tsmiHelp.DropDownItems.AddRange(new ToolStripItem[] { tsmiAbout });
        tsmiHelp.Name = "tsmiHelp";
        tsmiHelp.Size = new Size(53, 24);
        tsmiHelp.Text = "說明";
        // 
        // tsmiAbout
        // 
        tsmiAbout.Name = "tsmiAbout";
        tsmiAbout.Size = new Size(224, 26);
        tsmiAbout.Text = "關於";
        tsmiAbout.Click += tsmiAbout_Click;
        // 
        // lvwWord
        // 
        lvwWord.Columns.AddRange(new ColumnHeader[] { colWord, colPhonogram, colSoundPath, colExplain });
        lvwWord.Dock = DockStyle.Fill;
        lvwWord.FullRowSelect = true;
        lvwWord.GridLines = true;
        lvwWord.Location = new Point(0, 28);
        lvwWord.Name = "lvwWord";
        lvwWord.Size = new Size(1000, 544);
        lvwWord.TabIndex = 1;
        lvwWord.UseCompatibleStateImageBehavior = false;
        lvwWord.View = View.Details;
        // 
        // colWord
        // 
        colWord.Text = "Word";
        colWord.Width = 150;
        // 
        // colPhonogram
        // 
        colPhonogram.Text = "Phonogram";
        colPhonogram.Width = 150;
        // 
        // colSoundPath
        // 
        colSoundPath.Text = "SoundPath";
        colSoundPath.Width = 220;
        // 
        // colExplain
        // 
        colExplain.Text = "Explain";
        colExplain.Width = 450;
        // 
        // ssrWord
        // 
        ssrWord.ImageScalingSize = new Size(20, 20);
        ssrWord.Items.AddRange(new ToolStripItem[] { tsslMessage });
        ssrWord.Location = new Point(0, 572);
        ssrWord.Name = "ssrWord";
        ssrWord.Size = new Size(1000, 28);
        ssrWord.TabIndex = 2;
        ssrWord.Text = "ssrWord";
        // 
        // tsslMessage
        // 
        tsslMessage.Name = "tsslMessage";
        tsslMessage.Size = new Size(84, 22);
        tsslMessage.Text = "請開啟檔案";
        // 
        // frmTSVFile
        // 
        AutoScaleDimensions = new SizeF(9F, 19F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 600);
        Controls.Add(lvwWord);
        Controls.Add(ssrWord);
        Controls.Add(mnsWord);
        MainMenuStrip = mnsWord;
        MinimumSize = new Size(760, 420);
        Name = "frmTSVFile";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "TSV 資料檔讀取程式";
        FormClosing += frmTSVFile_FormClosing;
        Load += frmTSVFile_Load;
        mnsWord.ResumeLayout(false);
        mnsWord.PerformLayout();
        ssrWord.ResumeLayout(false);
        ssrWord.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
}
