using GreenSeed_pboproject.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenSeed_pboproject.Views {
    public partial class FORMTEST : Form {
        public FORMTEST() {
            InitializeComponent();
            //AdminSeeder.Seed();
        }

        private void btnSave_Click(object sender, EventArgs e) {
            label1.Text = "LABEL DIKLIK OLEH PICTURE BOX";
        }

        private void FORMTEST_Load(object sender, EventArgs e) {

        }
    }
}
