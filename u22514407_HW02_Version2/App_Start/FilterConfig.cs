using System.Web;
using System.Web.Mvc;

namespace u22514407_HW02_Version2
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
