using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalApi
{
    //מגדיר נקודת גישה מרכזית לשכבת ה-DAL
    public interface IDal
    {
        IProduct Product { get; }
        ICustomer Customer { get; }
        ISale Sale { get; }
    }
}
