using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountersFactory.bus
{
    public class StepCounter : Counter
    {
        private int step;

        public StepCounter() : base()
        {
            this.step = 0;
        }

        public StepCounter(int serialNumber, int value, EnumColor color, Date madeDate, EnumCounterType type, int step) : base(serialNumber, value, color, madeDate, type)
        {
            this.step = step;
        }

        public int Step
        {
            get { return this.step; }
            set { this.step = value; }
        }

        public string GetStepState()
        {
            string state;
            state = base.GetCounterState() + " | " + this.step;
            return state;
        }
    }
}
