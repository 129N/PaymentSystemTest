using System;

namespace YFTWRG_2
{
    public class Work

    {
        private readonly string name;
        private readonly int requiredTime;
        private readonly int materialCosts;
        private readonly int working_time;


        // Constructor
        public Work(string _name, int _requiredTime, int _materialCosts)
        {
             name = _name;
             requiredTime = _requiredTime;
             materialCosts = _materialCosts ;
            
            
        }


        public string Name => name;
        public int RequiredTime => requiredTime;
        public int MaterialCosts => materialCosts;
        public int Hours => RequiredTime / 60;
        public int Minutes => RequiredTime % 60;
       


        // time = 
        // servicetotalcosts = materialCosts + (requiredtime*)


    }
}
