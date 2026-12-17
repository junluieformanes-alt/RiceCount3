namespace RiceCount;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (sender, e) =>
            MessageBox.Show(e.Exception.Message, "RiceCount", MessageBoxButtons.OK, MessageBoxIcon.Error);
        Application.Run(new FrmLogin());
    }
}
