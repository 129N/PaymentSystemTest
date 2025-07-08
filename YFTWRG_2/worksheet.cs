using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YFTWRG_2
{
    public partial class worksheet : Form
    {
        public event EventHandler<List<Work>> WorksheetUpdated;

        private List <Work> works = new List<Work> ();
        //private object Material_Cost_Display;

        private bool unsavedcall = true;

        public worksheet(List<Work> works)
        {
            this.works = works;
            InitializeComponent();
            fillform();
            

        }

        private void fillform()
        {

            Main_Freight.HorizontalScroll.Maximum = 0;
            Main_Freight.VerticalScroll.Visible = false;
            Main_Freight.AutoScroll = true;
            Main_Freight.AutoScrollPosition = Point.Empty;


            int XposNOW = 10;
            int XposMC = 170;
            int XposRTIM = 370;
            int XposTC = 500;


            Label Name_Oof_W = new Label();
            Label Req_Min = new Label();
            Label MC = new Label();
            Label Total_C = new Label();

            Name_Oof_W.Text = "Name Of Work";            
            MC.Text = "Material Costs";
            Req_Min.Text = "Time";
            Total_C.Text = "Total Costs";

            Name_Oof_W.Location = new Point(XposNOW, 5);
            MC.Location = new Point(XposMC, 5);
            Req_Min.Location = new Point(XposRTIM, 5);           
            Total_C.Location = new Point(XposTC, 5);

            Name_Oof_W.Font = new Font(Name_Oof_W.Font, FontStyle.Bold);
            Req_Min.Font = new Font(Req_Min.Font, FontStyle.Bold);
            MC.Font = new Font(MC.Font, FontStyle.Bold);
            Total_C.Font = new Font(Total_C.Font, FontStyle.Bold);

            Main_Freight.Controls.Add(Name_Oof_W);
            Main_Freight.Controls.Add(Req_Min);
            Main_Freight.Controls.Add(MC);
            Main_Freight.Controls.Add(Total_C);


            int Yposition = 50;
            int id = 0;

            foreach (Work work in works) {


                //label name section
                Label name_label = new Label();
                name_label.Text = work.Name;
                name_label.Location = new Point(10, Yposition);
                Main_Freight.Controls.Add(name_label);


                //material costs section
                Label material_cost_label = new Label();
                material_cost_label.Text = work.MaterialCosts.ToString();
                material_cost_label.Location = new Point(220, Yposition);
                Main_Freight.Controls.Add(material_cost_label);


                //Working time costs
                Label required_time_label = new Label();
                required_time_label.Text = work.RequiredTime.ToString() + " mins";
                required_time_label.Location = new Point(340, Yposition);
                Main_Freight.Controls.Add(required_time_label);

                //Total costs
                Label Total_Service_cost_label = new Label();
                //Total_Service_cost_label.Text = work.TotalserviceCosts.ToString()+ "Ft";
                Total_Service_cost_label.Name = $"{id}";
                Total_Service_cost_label.Text = "0";     
                Total_Service_cost_label.Location = new Point(480, Yposition);
                Main_Freight.Controls.Add(Total_Service_cost_label);



                // Check box 
                CheckBox checkBox_a = new CheckBox();
                checkBox_a.Name = $"{id++}";
                checkBox_a.Location = new Point(440, Yposition - 5);
                checkBox_a.CheckedChanged += checkBox1_CheckedChanged;
                Main_Freight.Controls.Add(checkBox_a);

             
            
                Yposition = Yposition + 100;
            }

        }

        private void Main_Freight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<Work> works1 = new List<Work>();  
            
            foreach(Control control in Main_Freight.Controls)
            {
                if (!(control is CheckBox checkBox)) continue;

                bool isChecked = checkBox.Checked;
                if (isChecked) works1.Add(works[int.Parse(checkBox.Name)]);

                            }
            unsavedcall = false;

            WorksheetUpdated?.Invoke(this, works1);
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            common cm = new common();

            if (checkBox.Checked)
            {
                /*
                int previousValueMC = int.Parse(Material_Cost_value.Text);
                int updatedValueMC = previousValueMC + works[int.Parse(checkBox.Name)].MaterialCosts;

                int previousValueSC = int.Parse(Time_cost_value.Text.Replace(" Ft", ""));
                int updatedValueSC = previousValueSC + cm.Fee_of_service(cm.round_up_function(works[int.Parse(checkBox.Name)].RequiredTime));
                */


                
                //int previousValueMC = 0; // Initialize to a default value
                /*
                if (!string.IsNullOrEmpty(Material_Cost_value.Text))
                {
                    int.TryParse(Material_Cost_value.Text, out previousValueMC);
                }
                */

                int previousValueMC = int.Parse(Material_Cost_value.Text.Replace(" Ft", "")); 
                int updatedValueMC = previousValueMC + works[int.Parse(checkBox.Name)].MaterialCosts; // works[int.Parse(checkBox.Name)] Material cost's value will be added

                int previousValueSC = int.Parse(Time_cost_value.Text.Replace(" Ft", ""));
                int updatedValueSC = previousValueSC + cm.Fee_of_service(cm.round_up_function(works[int.Parse(checkBox.Name)].RequiredTime));


                //int time_calculate = (works[int.Parse(checkBox.Name)].RequiredTime / 60) * 15000;


                Label Total_Service_cost_label = new Label();
                Total_Service_cost_label.Text = "";

                Material_Cost_value.Text = updatedValueMC.ToString() + " Ft"; //+"Ft"
                Time_cost_value.Text = updatedValueSC.ToString() + " Ft";



                foreach (Control coonotrol in Main_Freight.Controls)
                {
                    if (coonotrol is Label)
                    {
                        if (coonotrol.Name == checkBox.Name)
                        {
                            double requiredtime = (works[int.Parse(checkBox.Name)].RequiredTime);
                            double  divide = requiredtime / 60;

                            var mul = divide * 15000;


                            coonotrol.Text =  mul.ToString();
                            //coonotrol.Text = ((works[int.Parse(checkBox.Name)].RequiredTime % 60) * 15000).ToString();

                            //coonotrol.Text = "hdhhhh";
                        }
                     
                    }

                }
            }
            else
            {

                /*
                int previousValueMC = int.Parse(Material_Cost_value.Text);
                int updatedValueMC = previousValueMC - works[int.Parse(checkBox.Name)].MaterialCosts;

                int previousValueSC = int.Parse(Time_cost_value.Text.Replace(" Ft", ""));
                int updatedValueSC = previousValueSC + cm.Fee_of_service(cm.round_up_function(works[int.Parse(checkBox.Name)].RequiredTime));



                Label Total_Service_cost_label = new Label();
                Total_Service_cost_label.Text = "";

                Material_Cost_value.Text = updatedValueMC.ToString();
                Time_cost_value.Text = updatedValueSC.ToString() + " Ft";
                */

                /*
                foreach (Control coonotrol in Main_Freight.Controls)
                {
                    double requiredtime = (works[int.Parse(checkBox.Name)].RequiredTime);
                    double divide = requiredtime / 60;

                    var mul = divide * 15000;


                    coonotrol.Text = mul.ToString();

                }
                */
                Label Total_Service_cost_label = new Label();
                
                int previousValueMC = int.Parse(Material_Cost_value.Text.Replace(" Ft", ""));
                int updatedValueMC = previousValueMC - works[int.Parse(checkBox.Name)].MaterialCosts;

                int previousValueSC = int.Parse(Time_cost_value.Text.Replace(" Ft", ""));
                int updatedValueSC = previousValueSC - cm.Fee_of_service(cm.round_up_function(works[int.Parse(checkBox.Name)].RequiredTime));




                Total_Service_cost_label.Text = "NULLLLLLL";

                Material_Cost_value.Text = updatedValueMC.ToString() + " Ft";
                Time_cost_value.Text = updatedValueSC.ToString() + " Ft";

                
                foreach (Control coonotrol in Main_Freight.Controls)
                {
                    if (coonotrol is Label)
                    {
                        if (coonotrol.Name == checkBox.Name)
                        {
                            coonotrol.Text = "0";
                        }

                    }

                }


            }

            unsavedcall = false;

            
        }

        /*
        private void Register_Btn_Click(object sender, EventArgs e)
        {
            List<Work> ModifiedWorks = new List<Work>();

            foreach (Control control in Main_Freight.Controls)
            {
                if (!(control is CheckBox checkBox)) continue;

                bool isChecked = checkBox.Checked;
                if (isChecked) ModifiedWorks.Add(works[int.Parse(checkBox.Name)]);
            }

            unsavedcall = false;

            WorksheetUpdated?.Invoke(this, ModifiedWorks);
            this.Close();
        }
        */

       

        private void worksheet_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (unsavedcall)
            {
                DialogResult response = MessageBox.Show("You did not the save changes. Are you really okay that you want to close?", "Confirm", MessageBoxButtons.YesNo);
                if (response == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
    }


