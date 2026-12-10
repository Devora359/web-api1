using System;
using System.Collections.Generic;
using System.Text;
using Zxcvbn;

namespace Services
{
    public class StromgPassUserService : IStromgPassUserService
    {
        public int GetStrongPass(string password)
        {




            return Zxcvbn.Core.EvaluatePassword(password).Score;


        }


    }
}
