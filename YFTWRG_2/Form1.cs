using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static YFTWRG_2.Work;


namespace YFTWRG_2
{

    
    public partial class Form1 : Form
    {
        private List<Work> _Work;
        //private Loader<T> _loader;


        List<List<Work>> works_list = new List<List<Work>>();

        private string filepath;
        //private List<List<Work>> work_list;
        private TimeSpan timeElapsed;
        private DateTime startTime;

        public Form1()
        {
            InitializeComponent();
            workSheetToolStripMenuItem.Enabled = false;
            paymentToolStripMenuItem.Enabled = false;
        }


       
        private void loadSheetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
           
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filepath = openFileDialog.FileName;

            }
            Loader<Work> loader = new Loader<Work>(filepath);
            _Work = loader.LoadFile();

            workSheetToolStripMenuItem.Enabled = true;

         
        }

        


        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to exit?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string current_date = DateTime.Now.ToString("yyyy, MMMM dd");
            MessageBox.Show($"Current Date:{current_date}\n Neptun Code:YFTWRG");
        }

        //here
        private void workSheetToolStripMenuItem_Click(object sender, EventArgs e)
        {

            worksheet worksheet = new worksheet(_Work);
            worksheet.WorksheetUpdated += WorksheetUpdatedHandler;
            worksheet.Show();

            //Payment payment = new Payment(works_list, timeElapsed);
            //payment.resetMethod();
        }

       

        private void WorksheetUpdatedHandler(object sender, List<Work> updatedWorks)
        {
            _Work = updatedWorks;
            //Disable Worksheet, enable Payement or Load file

            works_list.Add(_Work);
            paymentToolStripMenuItem.Enabled = true;
        }

        private void Form1_Click(object sender, EventArgs e)
        {

        }

        private void paymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TimeSpan elapsedTime = DateTime.Now - startTime;
            Payment payment_tab = new Payment(works_list, elapsedTime);
            payment_tab.Show();

            Payment payment = new Payment(works_list, timeElapsed);
            payment.resetMethod();
            workSheetToolStripMenuItem.Enabled = false;
        //    paymentToolStripMenuItem.Enabled = false;
        }

        public void DisableWorksheetMenuItem()
        {
            workSheetToolStripMenuItem.Enabled = false;
            paymentToolStripMenuItem.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }

    internal class T
    {
    }
}
