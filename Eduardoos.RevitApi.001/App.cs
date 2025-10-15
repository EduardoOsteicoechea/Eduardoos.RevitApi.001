using Autodesk.Revit.UI;

namespace Eduardoos.RevitApi 
{
	public class App : IExternalApplication
	{
		public Result OnShutdown(UIControlledApplication application)
		{
			try 
			{
				System.Windows.MessageBox.Show($"Working");
			}
			catch (System.Exception ex)
			{
				System.Windows.MessageBox.Show($"{ex.Message}\n\n{ex.StackTrace}");
				return Result.Failed;
			}
			throw new System.NotImplementedException();
		}

		public Result OnStartup(UIControlledApplication application)
		{
			throw new System.NotImplementedException();
		}
	}
}