using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HospitalManagementSystemCSharp
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PatientRegistration obj = new PatientRegistration();
            obj.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PatientInformation obj1 = new PatientInformation();
            obj1.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            PatientCheckOut obj2 = new PatientCheckOut();
            obj2.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {

            RoomInfo obj3 = new RoomInfo();
            obj3.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            StaffInformation obj4 = new StaffInformation();
            obj4.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ViewwPatientCheckOut obj5 = new ViewwPatientCheckOut();
            obj5.ShowDialog();
        }
    }
}
