using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YFTWRG_2
{
    internal class common
    {

        //Payment calculation 
        public int Fee_of_service(int time)
        {
            double ratio = (double)time / 60;
            int serviceFee = (int)(ratio * 15000);
            return serviceFee;
        }

        public int round_up_function(int value)
        {
            return (int)(Math.Ceiling((double)value / 30) * 30);
        }
    }
}
