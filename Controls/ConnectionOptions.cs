using System;
using System.Threading;
using System.Windows.Forms;
using MissionPlanner.Comms;
using MissionPlanner.GCSViews;
using MissionPlanner.Utilities;

namespace MissionPlanner.Controls
{
    public partial class ConnectionOptions : Form
    {
        // Thread signal. 
        public static ManualResetEvent tcpClientConnected = new ManualResetEvent(false);

        public ConnectionOptions()
        {
            InitializeComponent();

            CMB_serialport.Items.AddRange(SerialPort.GetPortNames());
            CMB_serialport.Items.Add("SSC4"); // 22dec2026_autoVehicleSelection
            CMB_serialport.Items.Add("SSC5"); // 22dec2026_autoVehicleSelection
            CMB_serialport.Items.Add("SSC6"); // 22dec2026_autoVehicleSelection
            CMB_serialport.Items.Add("SSC7"); // 22dec2026_autoVehicleSelection
            // commented under 22dec2026_autoVehicleSelection START
            //CMB_serialport.Items.Add("TCP");
            CMB_serialport.Items.Add("UDP");
            CMB_serialport.Items.Add("UDPCl");
            //CMB_serialport.Items.Add("WS");
            //CMB_serialport.Items.Add("via File"); // 12nov2026_mavfailoverSerial
            //CMB_serialport.Items.Add("via FileT"); //test
            // commented under 22dec2026_autoVehicleSelection END
            ThemeManager.ApplyThemeTo(this);

            MissionPlanner.Utilities.Tracking.AddPage(this.GetType().ToString(), this.Text);
        }

        private void BUT_connect_Click(object sender, EventArgs e)
        {
            var mav = new MAVLinkInterface();

            try
            {
                // Connect, but don't try to get params yet, the serial reader thread doesn't try to
                // read from this port until we add it to Comports, and it cannot be added to Comports
                // until the BaseStream is open.
                MainV2.instance.doConnect(mav, CMB_serialport.Text, CMB_baudrate.Text, getparams:false);

                MainV2.Comports.Add(mav);

                // It is now safe to fetch params
                mav.getParamList();

                MainV2._connectionControl.UpdateSysIDS();

                             

                // Close the form after successful connection
                this.Close(); //03june26_task1b
            }
            catch (Exception)
            {
            }
            
        }
    }
}