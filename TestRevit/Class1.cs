using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestRevit_2
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            Selection selElement = uidoc.Selection;

            string[] paramNames = { "ElementID", "Position_X1", "Position_Y1", "Position_Z1", "Position_X2", "Position_Y2", "Position_Z2" };

            Transaction trans = new Transaction(doc);
            trans.Start("Add and Set Wall Location");
          
            string path = Path.Combine(Path.GetTempPath(), "ShareParameter.txt");
            File.Create(path).Close();
            doc.Application.SharedParametersFilename = path;
            DefinitionFile defFile = doc.Application.OpenSharedParameterFile();

            SetNewParameterToWall(uidoc.Application, defFile, paramNames);
            doc.Regenerate();

            //Lấy tọa độ 2 đầu mút 
            foreach (ElementId eleId in selElement.GetElementIds())
            {
                Wall wall = doc.GetElement(eleId) as Wall;
                if (wall != null)
                {
                    LocationCurve locationCurve = wall.Location as LocationCurve;
                    XYZ startPoint = locationCurve.Curve.GetEndPoint(0);
                    XYZ endPoint = locationCurve.Curve.GetEndPoint(1);

                    SetParam(wall, "ElementID", wall.Id.ToString());
                    SetParam(wall, "Position_X1", startPoint.X.ToString());
                    SetParam(wall, "Position_Y1", startPoint.Y.ToString());
                    SetParam(wall, "Position_Z1", startPoint.Z.ToString());
                    SetParam(wall, "Position_X2", endPoint.X.ToString());
                    SetParam(wall, "Position_Y2", endPoint.Y.ToString());
                    SetParam(wall, "Position_Z2", endPoint.Z.ToString());
                }
            }

            trans.Commit();
            MessageBox.Show("Set dữ liệu tọa độ tường thành công!");
            return Result.Succeeded;
        }

        private void SetNewParameterToWall(UIApplication app, DefinitionFile myDefinitionFile, string[] paramNames)
        {
            DefinitionGroup myGroup = myDefinitionFile.Groups.Create("Revit API Course");

            CategorySet myCategories = app.Application.Create.NewCategorySet();
            Category myCategory = Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_Walls);
            myCategories.Insert(myCategory);

            InstanceBinding instanceBinding = app.Application.Create.NewInstanceBinding(myCategories);
            BindingMap bindingMap = app.ActiveUIDocument.Document.ParameterBindings;

            foreach (string name in paramNames)
            {
                ExternalDefinitionCreationOptions option = new ExternalDefinitionCreationOptions(name, SpecTypeId.String.Text);
                Definition myDefinition = myGroup.Definitions.Create(option);
                bindingMap.Insert(myDefinition, instanceBinding, GroupTypeId.Text);
            }
        }

        private void SetParam(Element ele, string paramName, string value)
        {
            foreach (Parameter para in ele.Parameters)
            {
                if (para.Definition.Name == paramName)
                {
                    try
                    {
                        para.Set(value);
                    }
                    catch (Exception) { }
                    break;
                }
            }
        }
    }
}

