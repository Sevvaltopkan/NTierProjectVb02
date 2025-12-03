using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Bll.Handlers
{
    public static class DelegateErrorHandler
    {
        public static T Execute<T>(Func<T> action)
        {
            try
            {
                return action();
            }
            catch
            {
                throw;
            }
        }
    }

}
