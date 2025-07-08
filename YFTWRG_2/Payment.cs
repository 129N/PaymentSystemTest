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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace YFTWRG_2
{
    public partial class Payment : Form
    {
        List<List<Work>> work_list;
        TimeSpan timeElapsed;

        public Payment(List<List<Work>> work_list, TimeSpan timeElapsed)
        {
            this.work_list = work_list;
            this.timeElapsed = timeElapsed;
            InitializeComponent();

            main_display();
        }

        private void main_display()
        {
            // Label create
            Label num_of_registered_work_counts = new Label();
            Label work_count_label = new Label();
            Label Material_cost_label = new Label();
            Label Service_cost_label = new Label();
            Label Invoice_label = new Label();
            Label Total_label = new Label();

            
            num_of_registered_work_counts.Text = "Worksheets:";
            work_count_label.Text = "Work count: ";
            Material_cost_label.Text = "Material Cost: ";
            Service_cost_label.Text = "Service Cost: ";
            Invoice_label.Text = "Invoice";
            Total_label.Text = "Total:";

          //Display thme with array 
           List<Label> labels = new List<Label>() { num_of_registered_work_counts, work_count_label, Material_cost_label, Service_cost_label, Invoice_label, Total_label };
           

            int x_position = 60;
            int y_position = 10;
            foreach (Label label_loop in labels)
            {
                label_loop.Location = new Point(x_position, y_position);
                y_position = y_position + 50;
                Panel_Main.Controls.Add(label_loop);
            }
            y_position = 10;
            x_position = x_position + 100;



            //Label workCount_two = new Label();
            //Label Material_cost_two = new Label();
            //Label Service_cost_two = new Label();


            //Instantiation
            common cm_2 = new common();

            int work_Amount = 0;
            int Material_Cost = 0;
            int ServiceTime_Cost = 0;
            int ServiceTime = 0;
            int total_InvoiceTime = 0;

            for (int i = 0; i < work_list.Count; i++)
            {
                for(int j = 0; j < work_list[i].Count; j++)
                {
                    work_Amount++;

                  
                    Material_Cost += work_list[i][j].MaterialCosts;
                    total_InvoiceTime += cm_2.round_up_function(work_list[i][j].RequiredTime);

                }
            }



            // number of registered work sheets 

            Label num_of_work_sheets = new Label();
            num_of_work_sheets.Text = work_list.Count.ToString();

        

            //Work Count:
            Label work_Amount_countversion = new Label();
            work_Amount_countversion.Text = work_Amount.ToString();

            //Total Material Cost:
            Label Total_Material_Cost_three = new Label();
            Total_Material_Cost_three.Text = Material_Cost.ToString() + "Ft";

            //Total Service Cost
            Label TotalServiceCost = new Label();
            TotalServiceCost.Text = cm_2.Fee_of_service(total_InvoiceTime).ToString() +"Ft";

            //Total Usage Service Invoice

            Label usageInvoice = new Label();
            usageInvoice.Text = total_InvoiceTime.ToString() + "mins";

            //Final Total Cost
            Label Total = new Label();
            Total.Text = (Material_Cost + ServiceTime_Cost + cm_2.Fee_of_service(total_InvoiceTime) ).ToString() + "Ft";

            List<Label> labels_list = new List<Label>() { num_of_work_sheets, work_Amount_countversion, Total_Material_Cost_three, TotalServiceCost, usageInvoice, Total };


            int Y_pos = 10;
            int X_Pos = 200;
           
            foreach (Label labels_Q in labels_list)
            {
                labels_Q.Location = new Point(X_Pos, Y_pos);
                Y_pos = Y_pos + 50;
            
                Panel_Main.Controls.Add(labels_Q);  
            }


        }

        public void resetMethod()
        {
            work_list.Clear();
            Panel_Main.Controls.Clear();

            Form1 form1 = new Form1();
            form1.DisableWorksheetMenuItem();

        }

     

        private void Panel_Main_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
