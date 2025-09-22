using SingleInstanceCore;
using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using static QuikDawEditor.EDITING.MiscMethods;

namespace QuikDawEditor;

public partial class App : Application, ISingleInstance
{
 
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        bool isFirstInstance = this.InitializeAsFirstInstance("QuikDawEditorxK579");

        if (!isFirstInstance)
        {  //If it's not the first instance, arguments are automatically passed to the first instance, so you can shut down the current instance
            MessageBox.Show("QuikDaw is already running");
            Current.Shutdown();
        }

         SetupExceptionHandling();

    }


    //protected override void OnStartup(StartupEventArgs e)
    //{
    //    base.OnStartup(e);

    //    SetupExceptionHandling();
    //}

    private void SetupExceptionHandling()
    {
        //AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        //    LogUnhandledException((Exception)e.ExceptionObject, "AppDomain.CurrentDomain.UnhandledException");

        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        AppDomain.CurrentDomain.FirstChanceException += CurrentDomain_FirstChanceException;

        //MessageBox.Sxhow("added unhandled exception handler");

    }

    private void CurrentDomain_FirstChanceException(object sender, System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs e)
    {
        //File.Create("D:\\QDcrashlogFirstChanceException.txt").Close();
        //if (ISLOADED)
        //    MessageBox.Sxhow("firstchance exception");
        //else
        //    MessageBox.Sxhow("Unloaded firstchance exception");

    }

    //private static Logger _logger = LogManager.GetCurrentClassLogger();

    //private void LogUnhandledException(Exception exception, string source)
    //{
    //    //string message = $"Unhandled exceptiothat ({source})";
    //    try
    //    {
    //        MessageBox.Sxhow("unhandled exceptioN");

    //        //System.Reflection.AssemblyName assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName();
    //        //message = string.Format("Unhandled exception in {0} v{1}", assemblyName.Name, assemblyName.Version);
    //    }
    //    catch (Exception ex)
    //    {
    //        MessageBox.Sxhow ("couldnt handle unhandled excetpoin");
    //      //  _logger.Error(ex, "Exception in LogUnhandledException");
    //    }
    //    finally
    //    {
    //        //_logger.Error(exception, message);
    //    }
    //}

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        Exception ex = e.ExceptionObject as Exception;
        ReleaseResources();
        File.Create("D:\\QDcrashlog_Current domain unhandled exception.txt").Close();
        MessageBox.Show("***Current domain unhandled exception: Some dll produced an unhandled exception:\n" + ex.Message + "\n\nReleasing resources and exiting program now.");

        //ex.InnerException.ToString();

        try 
        {
            if (Application.Current != null)
            {
                Application.Current.Shutdown();
                SingleInstance.Cleanup();
            }
        }
        catch{ }
    }


    private void Application_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
       // e.Handled = true;

        ReleaseResources();
        MessageBox.Show("###Application dispatcher unhandled exception... An unhandled exception occurred:\n\n" + e.Exception.Message + "\n\nReleasing resources and exiting program now.",
            "", MessageBoxButton.OK, MessageBoxImage.Exclamation, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
        
        Application.Current.Shutdown();
        SingleInstance.Cleanup();
        //Environment.Exit(0);

    }


      public void OnInstanceInvoked(string[] args)
    {
        //Raised on the first instance: what to do with the args another instance has sent
      

    }

    private void Application_Exit(object sender, ExitEventArgs e)
    {
        //Do not forget to cleanup
        SingleInstance.Cleanup();
     }


}
