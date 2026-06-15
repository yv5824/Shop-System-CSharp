using DalApi;
using DalXml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Dal;

//מממשת את הממשק IDal
internal sealed class DalList : IDal
{
    private DalList()
    {

    }
    private static readonly DalList instance = new DalList();
    public static DalList Instance
    {
        get { return instance; }
    }
    public ICustomer Customer => new CustomerImplementation();
    public IProduct Product => new ProductImplementation();
    public ISale Sale => new SaleImplementation();

}


