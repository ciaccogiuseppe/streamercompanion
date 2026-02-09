using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TwitchLib.Api;
using TwitchLib.Api.Services;
using TwitchLib.Api.Services.Events.LiveStreamMonitor;
using TwitchLib.Client;
using TwitchLib.Client.Enums;
using TwitchLib.Client.Events;
using TwitchLib.Client.Extensions;
using TwitchLib.Client.Models;
using TwitchLib.Communication.Clients;
using TwitchLib.Communication.Events;
using TwitchLib.Communication.Models;
using TwitchLib.PubSub;
using TwitchLib.PubSub.Events;

namespace streamerCompanion
{
    
    public partial class Form1 : Form
    {
        public static bool LiveStatus = false;
        public static bool ChatStatus = false;
        public static bool ConnectionStatus = false;
        public static bool APIStatus = false;
        public static bool PubSubStatus = false;

        private Timer GUIStatusTimer = new Timer();

        Form_Overlay ChildForm = new Form_Overlay();
        Form_About AboutForm = new Form_About();

        
        
        private LiveStreamMonitorService Monitor;


        

        public static List<string> FormLog = new List<string>();

        public Form1()
        {
            InitializeComponent();
            Text = "streamerCompanion v" + Globals.BOT_VERSION + " - Control panel";

            ClientInitialize();
            TimersInitialize();

            GUIStatusTimer.Start();


        }

        private void TimersInitialize()
        {
            GUIStatusTimer.Tick += new EventHandler(TimerEventProcessor);
            GUIStatusTimer.Interval = 200;
        }

        private void ClientInitialize()
        {

        }

        



        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text!= "" && Settings.json_settings.Commands.ContainsKey("!" + textBox1.Text))
            {
                //FormLog.Add("[COMMAND]\t" + textBox1.Text + "\n");
                TwClient.Client.InvokeMessageReceived(
                    "test",
                    "-1",
                    "test",
                    "test",
                    "0000000",
                    Color.Red,
                    null,
                    "!" + textBox1.Text,
                    new UserType(),
                    "",
                    "",
                    false,
                    0,
                    "",
                    false,
                    false,
                    false,
                    false,
                    false,
                    false,
                    false,
                    new Noisy(),
                    "",
                    "",
                    null,
                    null,
                    0,
                    0.0f);
                textBox1.Text = "";
            }
        }


        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if(AboutForm != null)
            
            AboutForm.Close();
            AboutForm = new Form_About();
            AboutForm.Show();
        }


        private int i = 0;
        private static int control = 0;
        
        
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
        }


        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (control == 0)
            {
                label_LiveStatus.Text = "Offline";
                label_LiveStatus.ForeColor = Color.Red;
            }
            else
            {
                label_LiveStatus.Text = "Online";
                label_LiveStatus.ForeColor = Color.DarkGreen;
            }
            //backgroundWorker1.RunWorkerAsync();
        }

        private void TimerEventProcessor(Object myObject, EventArgs myEventArgs)
        {
            GUIStatusTimer.Stop();

            if(LiveStatus == true)
            {
                label_LiveStatus.Text = "Online";
                label_LiveStatus.ForeColor = Color.DarkGreen;
            }
            else
            {
                label_LiveStatus.Text = "Offline";
                label_LiveStatus.ForeColor = Color.Red;
            }

            if(ChatStatus == true)
            {
                ReconnectButton.Enabled = false;
                label4.Text = "Connected";
                label4.ForeColor = Color.DarkGreen;
            }
            else
            {
                ReconnectButton.Enabled = true;
                label4.Text = "Not connected";
                label4.ForeColor = Color.Red;
            }
            if(OverlayNew.connectedUsers.Count > 0)
            {
                label2.Text = "Connected";
                label2.ForeColor = Color.DarkGreen;
            }
            else
            {
                label2.Text = "Not connected";
                label2.ForeColor = Color.Red;
            }

            while(FormLog.Count != 0)
            {
                logTextBox.AppendText(FormLog[0]);
                FormLog.RemoveAt(0);
                logTextBox.ScrollToCaret();
            }
            //FormLog.Clear();
            while (Program.FormLog.Count != 0)
            {
                logTextBox.AppendText(Program.FormLog[0]);
                Program.FormLog.RemoveAt(0);
                logTextBox.ScrollToCaret();
            }
            //backgroundWorker1.RunWorkerAsync();
            GUIStatusTimer.Start();

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void ReconnectButton_Click(object sender, EventArgs e)
        {
            if (!TwClient.Client.IsConnected)
                TwClient.Client.Connect();
            TwClient.PubSubClient.Connect();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {

                if (textBox1.Text != "")
                {

                   



                    //FormLog.Add("[COMMAND]\t" + textBox1.Text + "\n");

                    TwClient.Client.InvokeMessageReceived(
                    "test",
                    "-1",
                    "test",
                    "test",
                    "0000000",
                    Color.Red,
                    null,
                    "!" + textBox1.Text,
                    new UserType(),
                    "",
                    "",
                    false,
                    0,
                    "",
                    true,
                    true,
                    true,
                    true,
                    false,
                    false,
                    false,
                    new Noisy(),
                    "",
                    "",
                    null,
                    null,
                    0,
                    0.0f);

                    textBox1.Text = "";
                }
            }
        }

        private void force_reconnect_Click(object sender, EventArgs e)
        {
            if(TwClient.Client.IsConnected)
            {
                TwClient.Client.Disconnect();
            }
            TwClient.Client.Connect();
            TwClient.PubSubClient.Connect();
        }

        private void reload_settings_Click(object sender, EventArgs e)
        {
            Program.settings = new Settings();
        }
    }
}
