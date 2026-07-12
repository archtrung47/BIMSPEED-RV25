using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Autodesk.Revit.Attributes;

namespace hello_world
{
    [Transaction(TransactionMode.Manual)]
    public class HelloWordcmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {

           // var a = 1 + 1;

            //string a = null;
            //var b = a.ToList();

            MessageBox.Show(messageBoxText: "hello world, I'm leaning Revit API 2025", "revitn api", MessageBoxButton.OK,
                icon: MessageBoxImage.Information);
            
            
            return Result.Succeeded;



        }
    }
}
