using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template_Method
{
    public class WoodHouse : HouseBuilder
    {
        protected override void BuildFoundation()
        {
            Log?.Invoke("Легкий фундамент для дерев'яного будинку");
        }

        protected override void BuildWalls()
        {
            Log?.Invoke("Зведення дерев'яних стін");
        }

        protected override void BuildRoof()
        {
            Log?.Invoke("Встановлення даху з дерева");
        }
    }
}
