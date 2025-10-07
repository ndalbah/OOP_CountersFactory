using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountersFactory.bus
{
    public class ModuloNCounter : Counter
    {
        private int maxLimit;

        public ModuloNCounter() : base() 
        {
            this.maxLimit = 0;
        }

        public ModuloNCounter(int serialNumber, int value, EnumColor color, Date madeDate, EnumCounterType type, int maxLimit) : base(serialNumber, value, color, madeDate, type)
        {
            this.maxLimit = maxLimit;
        }

        public int MaxLimit
        {
            get { return this.maxLimit; }
            set { this.maxLimit = value; }
        }

        public string GetModuloState()
        {
            string state;
            state = base.GetCounterState() + " | " + this.maxLimit;
            return state;
        }
    }
}
