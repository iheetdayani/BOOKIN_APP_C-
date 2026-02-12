using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace BOOKING_APP
{
    public partial class SUMMARY : Form
    {
        public SUMMARY()
        {
            InitializeComponent();
        }

        private void SUMMARY_Load(object sender, EventArgs e)
        {
            
        }

        private void SUMMARY_Load_1(object sender, EventArgs e)
        {
            lbllname.Text = BOOKING.fname;
            lbllname.Text = BOOKING.lname;
            lbldocno.Text = BOOKING.DocumentNo;
            lblto.Text = BOOKING.To;
            lblfrom.Text = BOOKING.From;
            lblstartdate.Text = BOOKING.starttrip;
            lblendate.Text = BOOKING.endtrip;
            lblbagge.Text = BOOKING.baggege;
        }
    }
}
