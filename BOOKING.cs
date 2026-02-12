using System.Reflection.Metadata;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BOOKING_APP
{
    public partial class BOOKING : Form
    {
        public BOOKING()
        {
        InitializeComponent();
        }
        public static string fname, lname, To, From, DocumentNo, baggege, monthcalen, datepicker1, datepicker2, starttrip, endtrip, issudate, expirydate;
        public static bool IDCARD, PASSPORT;
        private void Form1_Load(object sender, EventArgs e)
        {
            monthCalendar1.MaxSelectionCount = 100;
            monthCalendar1.ShowToday = true;
            numericUpDown1.Increment = 5;
            numericUpDown1.ReadOnly = true;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if(RBPASSPORT.Checked) 
                {
                LBLDOCNO.Text = "Passport No";
                LBLEXPDATE.Text = "passportexpirydate";
                LBLISSUEDATE.Text = "passport no";
                }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            fname = TXTFNAME.Text;
            lname = TXTLASTNAME.Text;
            To = TXTTO.Text;
            From = TXTFORM.Text;
            DocumentNo = TXTDOCUMENT.Text;
            datepicker1 = dateTimePicker1.Text;
            datepicker2 = dateTimePicker2.Text;
            starttrip = monthCalendar1.SelectionStart.ToString();
            endtrip = monthCalendar1.SelectionStart.ToString();

            baggege = numericUpDown1.Value.ToString();
            this.Hide();
            SUMMARY c1 = new SUMMARY();
            c1.Show();
        }
    }
}
