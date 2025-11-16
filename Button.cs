using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chaykalak_10.C_
{
    internal class Button
    {
        public event Action OnClick;

        public void Click()
        {
            OnClick?.Invoke();
        }
    }
}
