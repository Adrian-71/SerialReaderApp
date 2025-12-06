using System;
using System.IO.Ports;
using System.Windows.Forms;

namespace SerialReaderApp
{
    public partial class Form1 : Form
    {
        private SerialPort serialPort;

        public Form1()
        {
            InitializeComponent();
            serialPort = new SerialPort();
            serialPort.DataReceived += SerialPort_DataReceived;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadPorts();

            // Setează baud rate implicit
            comboBoxBaud.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            comboBoxBaud.SelectedIndex = 0;
        }

        private void LoadPorts()
        {
            comboBoxPorts.Items.Clear();
            comboBoxPorts.Items.AddRange(SerialPort.GetPortNames());
            if (comboBoxPorts.Items.Count > 0)
                comboBoxPorts.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPorts();
            MessageBox.Show("Lista porturilor a fost actualizată!");
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (!serialPort.IsOpen)
                {
                    serialPort.PortName = comboBoxPorts.SelectedItem.ToString();
                    serialPort.BaudRate = int.Parse(comboBoxBaud.SelectedItem.ToString());
                    serialPort.Parity = Parity.None;
                    serialPort.DataBits = 8;
                    serialPort.StopBits = StopBits.One;

                    serialPort.Open();
                    toolStripStatusLabel1.Text = "Conectat la " + serialPort.PortName;
                    toolStripStatusLabel1.ForeColor = System.Drawing.Color.Green;

                }
            }
            catch (Exception ex)
            {
                toolStripStatusLabel1.Text = "Eroare: " + ex.Message;
                toolStripStatusLabel1.ForeColor = System.Drawing.Color.Red;

            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                serialPort.Close();
                toolStripStatusLabel1.Text = "Neconectat";
                toolStripStatusLabel1.ForeColor = System.Drawing.Color.Red;


            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string data = serialPort.ReadExisting();
            this.Invoke(new Action(() =>
            {
                textBox1.AppendText($"[{DateTime.Now:HH:mm:ss}] {data}{Environment.NewLine}");
            }));
        }
    }
}