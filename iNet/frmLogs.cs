using System;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace iNet
{
    public partial class frmLogs : Form
    {
        private const int PING_INTERVAL_TIME = 1000;
        private const int BLINK_TIME = 50;

        private System.Timers.Timer m_Timer = new System.Timers.Timer();
        private BackgroundWorker bgWorker = new BackgroundWorker();

        public frmLogs()
        {
            InitializeComponent();
            Init();
        }

        private void Init()
        {
            string logFilePath = ConfigurationManager.AppSettings["log-file"];

            if (!string.IsNullOrWhiteSpace(logFilePath))
            {
                string directory = Path.GetDirectoryName(logFilePath);

                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                if (!File.Exists(logFilePath))
                    File.Create(logFilePath).Dispose();
            }

            m_Timer.SynchronizingObject = this;
            m_Timer.AutoReset = true;
            m_Timer.InitializeLifetimeService();
            m_Timer.GetLifetimeService();
            m_Timer.Interval = PING_INTERVAL_TIME;
            m_Timer.Elapsed += M_Timer_Elapsed;

            //txtbxTimer.Text = "00:00:00";

            bgWorker.WorkerSupportsCancellation = true;
            bgWorker.DoWork += BgWorker_DoWork; ;
            bgWorker.RunWorkerCompleted += BgWorker_RunWorkerCompleted;

            //this.btnStop.BackColor = DEFAULT_DISABLED;

            //ClearLEDs();

            this.FormClosing += FrmLogs_FormClosing;
            this.Shown += FrmLogs_Shown;
        }

        private void FrmLogs_Shown(object sender, EventArgs e)
        {
            m_Timer.Start();
        }

        private void FrmLogs_FormClosing(object sender, FormClosingEventArgs e)
        {
            m_Timer.Stop();
        }


        private void BgWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            //throw new NotImplementedException();
            Thread.Sleep(PING_INTERVAL_TIME * 10);
        }

        private void BgWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!bgWorker.IsBusy)
            {
                this.txtbxLogs.Clear();
                ReadFile(ConfigurationManager.AppSettings["log-file"]);
                this.txtbxLogs.Invalidate();
            }
        }

        private static volatile object m_lock = new object();

        private void M_Timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (Monitor.TryEnter(m_lock, -1))
            {
                //bgWorker.RunWorkerAsync();
                this.txtbxLogs.Clear();
                ReadFile(System.Configuration.ConfigurationSettings.AppSettings["log-file"]);
                this.txtbxLogs.Invalidate();

                //Thread.Sleep(PING_INTERVAL_TIME * 10);
            }
        }

        private void ReadFile(string fPath)
        {
            StringBuilder content = new StringBuilder();

            using (StreamReader fs = new StreamReader(fPath))
            {
                while (!fs.EndOfStream)
                {
                    content.AppendLine(fs.ReadLine());
                    this.txtbxLogs.Text = content.ToString();
                }

                fs.DiscardBufferedData();
                fs.Close();
                fs.Dispose();
            }
        }
    }
}
