using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iNet
{
    public partial class frmMain : Form
    {
        private const int PING_INTERVAL_TIME = 1000;
        private const int BLINK_TIME = 50;
        private frmLogs m_LogsForm = null;

        private const string IP_FIELD_MSG = "{0} : field can't be empty.";

        private const string IPv4_REGEX = @"^(([0-9])|([1-9][0-9])|(1([0-9]{2}))|(2[0-4][0-9])|(25[0-5]))((\.(([0-9])|([1-9][0-9])|(1([0-9]{2}))|(2[0-4][0-9])|(25[0-5]))){3})$";
        private const string IP_VALIDATION_MSG = "IP [{0}] doesn't valid.";
        private Regex m_RE_IPv4 = new Regex(IPv4_REGEX, RegexOptions.Compiled);

        private const string DOMAIN_REGEX = @"^((?!-)[A-Za-z0–9-]{1,63}(?<!-)\.)+[A-Za-z]{2,6}$";
        private const string DOMAIN_VALIDATION_MSG = "Domain [{0}] doesn't valid.";
        private Regex m_RE_DOMAIN = new Regex(DOMAIN_REGEX, RegexOptions.Compiled);


        private Stopwatch m_Watch = new Stopwatch();
        private System.Timers.Timer m_Timer = new System.Timers.Timer();

        private delegate void setIpPing(bool isSuccess = false);

        private BackgroundWorker bgWorker = new BackgroundWorker();
        private CancellationTokenSource cancellationTokenSrc = null;

        private Color DEFAULT_DISABLED = Color.Gainsboro;

        public frmMain()
        {
            InitializeComponent();
            Init();
        }

        private void Init()
        {
            this.m_Timer.SynchronizingObject = this;
            this.m_Timer.AutoReset = true;
            this.m_Timer.InitializeLifetimeService();
            this.m_Timer.GetLifetimeService();
            this.m_Timer.Interval = PING_INTERVAL_TIME;
            this.m_Timer.Elapsed += M_Timer_Elapsed;

            this.txtbxTimer.Text = "00:00:00";

            this.bgWorker.WorkerSupportsCancellation = true;
            this.bgWorker.DoWork += BgWorker_DoWork;
            this.bgWorker.RunWorkerCompleted += BgWorker_RunWorkerCompleted;

            this.m_LogsForm = new frmLogs();
            this.m_LogsForm.FormClosed += LogsForm_FormClosed;

            this.btnStop.BackColor = DEFAULT_DISABLED;

            this.ClearLEDs();
        }

        private void M_Timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                txtbxTimer.Text = m_Watch.Elapsed.ToString().Substring(0, 8);
            }
            catch (Exception ex)
            {
                //throw;
            }
        }

        private void ClearLEDs()
        {
            setP1();
            setP2();
            setP3();

            rdbtnIP1red.BackColor = Color.Black;
            rdbtnIP2red.BackColor = Color.Black;
            rdbtnIP3red.BackColor = Color.Black;
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            if (!bgWorker.IsBusy)
            {
                this.setRunningMode(true);
                bgWorker.RunWorkerAsync();
            }
            else
            {
                MessageBox.Show("System is busy ...", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
            }
        }

        private void BgWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            int max_time = 30;
            int count_time = 0;

            while (count_time < max_time)
            {
                startPing();
                count_time++;

                Thread.Sleep(PING_INTERVAL_TIME);
            }
        }

        private void BgWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            this.setRunningMode();
        }

        private void startPing()
        {
            sendPing(setP1, txtPing1.Text.Trim());
            sendPing(setP2, txtPing2.Text.Trim());
            sendPing(setP3, txtPing3.Text.Trim());
        }

        private void sendPing(setIpPing func, string host)
        {
            CancellationToken token = cancellationTokenSrc.Token;

            Task t1 = Task.Factory.StartNew(() =>
            {
                try
                {
                    if (!token.IsCancellationRequested)
                    {
                        Ping pingSender = new Ping();
                        PingReply reply = pingSender.Send(host, PING_INTERVAL_TIME * 3);

                        if (reply.Status == IPStatus.Success)
                            func(true);
                        else
                            func();
                    }
                }
                catch (Exception ex)
                {
                    func();
                }
            }, token);
        }

        private async void sendPingAsync(setIpPing func, string host)
        {
            Ping pingSender = new Ping();

            await Task.Run(() =>
            {
                try
                {
                    PingReply reply = pingSender.Send(host);

                    if (reply.Status == IPStatus.Success)
                        func(true);
                    else
                        func();
                }
                catch (Exception ex)
                {
                    func();
                }
            });
        }

        private void setP1(bool isSuccess = false)
        {
            rdbtnIP1red.BackColor =
            rdbtnIP1grn.BackColor = Color.White;

            Thread.Sleep(BLINK_TIME);

            if (isSuccess)
                rdbtnIP1grn.BackColor = Color.Green;
            else
                rdbtnIP1red.BackColor = Color.Red;
        }

        private void setP2(bool isSuccess = false)
        {
            rdbtnIP2red.BackColor =
            rdbtnIP2grn.BackColor = Color.White;

            Thread.Sleep(BLINK_TIME);

            if (isSuccess)
                rdbtnIP2grn.BackColor = Color.Green;
            else
                rdbtnIP2red.BackColor = Color.Red;
        }

        private void setP3(bool isSuccess = false)
        {
            rdbtnIP3red.BackColor =
            rdbtnIP3grn.BackColor = Color.White;

            Thread.Sleep(BLINK_TIME);

            if (isSuccess)
                rdbtnIP3grn.BackColor = Color.Green;
            else
                rdbtnIP3red.BackColor = Color.Red;
        }

        private void setRunningMode(bool isStopped = false)
        {
            this.grpbxInetPing.Enabled = false;

            if (isStopped)
            {
                cancellationTokenSrc = new CancellationTokenSource();

                m_Watch.Start();
                m_Timer.Start();

                this.btnRun.Enabled = this.chkbxIsEditing.Enabled = false;
                this.btnStop.Enabled = true;

                this.btnRun.BackColor = DEFAULT_DISABLED;
                this.btnStop.BackColor = Color.CadetBlue;

                this.ClearLEDs();
            }
            else
            {
                m_Timer.Stop();
                m_Watch.Stop();
                m_Watch.Reset();

                if (bgWorker.WorkerSupportsCancellation && bgWorker.CancellationPending)
                    bgWorker.CancelAsync();

                this.btnRun.Enabled = this.chkbxIsEditing.Enabled = true;
                this.btnStop.Enabled = false;

                this.btnRun.BackColor = Color.ForestGreen;
                this.btnStop.BackColor = DEFAULT_DISABLED;
            }
        }

        private void txtPing1_Validated(object sender, EventArgs e)
        {
            FieldValidation(lblPing1, txtPing1);
        }

        private void FieldValidation(Label lblPing, TextBox txtPing)
        {
            string txt = txtPing.Text.Trim();
            string msg = String.Empty;
            bool isValid = true;


            if (String.IsNullOrEmpty(txt))
            {
                msg = String.Format(IP_FIELD_MSG, lblPing.Text);
                isValid = false;
            }

            if (!m_RE_DOMAIN.IsMatch(txt))
            {
                msg = String.Format(DOMAIN_VALIDATION_MSG, txt);
                isValid = false;
            }

            else if (m_RE_DOMAIN.IsMatch(txt))
                return;

            if (!m_RE_IPv4.IsMatch(txt))
            {
                msg = String.Format(IP_VALIDATION_MSG, txt);
                isValid = false;
            }

            else if (m_RE_IPv4.IsMatch(txt))
                return;


            if (!isValid)
            {
                MessageBox.Show(msg,
                         "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);

                //txtPing.Focus();
            }
        }

        private void txtPing2_Validated(object sender, EventArgs e)
        {
            FieldValidation(lblPing2, txtPing2);
        }

        private void txtPing3_Validated(object sender, EventArgs e)
        {
            FieldValidation(lblPing3, txtPing3);
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            StringBuilder sbMsg = new StringBuilder();
            sbMsg.AppendFormat("{0} : {1}{2}{2}", "Develop By", "M. Raza us Samad", Environment.NewLine);
            sbMsg.AppendFormat("{0} : {1}{2}", "Created On", "23-Aug-2021", Environment.NewLine);

            MessageBox.Show(sbMsg.ToString(), "About", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                cancellationTokenSrc.Cancel(true);
                this.setRunningMode();
            }
            catch (Exception ex)
            {

            }
        }

        private void chkbxIsEditing_CheckedChanged(object sender, EventArgs e)
        {
            this.grpbxInetPing.Enabled = this.chkbxIsEditing.Checked;
        }

        private void btnShowLogs_Click(object sender, EventArgs e)
        {
            this.m_LogsForm.ShowDialog();
            //this.btnShowLogs.Enabled = false;
        }

        private void LogsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            //this.btnShowLogs.Enabled = true;
        }
    }
}
