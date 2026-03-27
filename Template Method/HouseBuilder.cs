using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template_Method
{
    public abstract class HouseBuilder
    {
        public Action<string> Log;

        public void BuildHouse()
        {
            Log?.Invoke("Початок будівництва...");

            BuildFoundation();
            BuildWalls();
            BuildRoof();

            Log?.Invoke("Будівництво завершено!");
        }

        protected abstract void BuildFoundation();
        protected abstract void BuildWalls();
        protected abstract void BuildRoof();
    }
}
