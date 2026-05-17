using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TSVFile
{
    public partial class frmTSVFile : Form
    {
        private readonly WordCollection _wordList = new WordCollection();
        private readonly frmAbout _about = new frmAbout();

        public frmTSVFile()
        {
            InitializeComponent();
        }

        private void frmTSVFile_Load(object sender, EventArgs e)
        {
            tsslMessage.Text = "請開啟檔案";
        }

        private void tsmiOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "TSV files (*.tsv)|*.tsv|Text files (*.txt)|*.txt|All files (*.*)|*.*";
                ofd.Title = "開啟檔案";
                ofd.InitialDirectory = Application.StartupPath;

                DialogResult result = ofd.ShowDialog(this);
                if (result != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                    _wordList.LoadFromStringArray(lines);
                    UpdateListView();
                    tsslMessage.Text = string.Format("已載入 {0} 筆資料：{1}", _wordList.Count, Path.GetFileName(ofd.FileName));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, string.Format("檔案讀取失敗：{0}", ex.Message), "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tsslMessage.Text = "檔案讀取失敗";
                }
            }
        }

        private void UpdateListView()
        {
            lvwWord.BeginUpdate();
            lvwWord.Items.Clear();

            foreach (WordItem item in _wordList)
            {
                ListViewItem lvi = new ListViewItem(item.Word);
                lvi.SubItems.Add(item.Phonogram);
                lvi.SubItems.Add(item.SoundPath);
                lvi.SubItems.Add(item.Explain);
                lvwWord.Items.Add(lvi);
            }

            lvwWord.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            lvwWord.EndUpdate();
        }

        private void tsmiExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tsmiAbout_Click(object sender, EventArgs e)
        {
            _about.ShowDialog(this);
        }

        private void frmTSVFile_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(this, "確定要離開嗎?", "離開", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
