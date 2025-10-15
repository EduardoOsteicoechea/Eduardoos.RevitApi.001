using Autodesk.Revit.UI;

namespace Eduardoos.RevitApi 
{
	public class App : IExternalApplication
	{
		public Result OnStartup(UIControlledApplication application)
		{
			try
			{
				System.Windows.MessageBox.Show($"Working");
				return Result.Succeeded;
			}
			catch (System.Exception ex)
			{
				System.Windows.MessageBox.Show($"{ex.Message}\n\n{ex.StackTrace}");
				return Result.Failed;
			}
		}

		public Result OnShutdown(UIControlledApplication application)
		{
			try 
			{
				System.Windows.MessageBox.Show($"Shutting Down");
				return Result.Succeeded;
			}
			catch (System.Exception ex)
			{
				System.Windows.MessageBox.Show($"{ex.Message}\n\n{ex.StackTrace}");
				return Result.Failed;
			}
		}
	}
}