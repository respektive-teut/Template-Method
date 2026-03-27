using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template_Method
{
    public class BrickHouse : HouseBuilder
    {
        protected override void BuildFoundation()
        {
            Log?.Invoke("Заливка бетонного фундаменту (цегляний будинок)");
        }

        protected override void BuildWalls()
        {
            Log?.Invoke("Зведення цегляних стін");
        }

        protected override void BuildRoof()
        {
            Log?.Invoke("Встановлення даху з черепиці");
        }
    }
}
