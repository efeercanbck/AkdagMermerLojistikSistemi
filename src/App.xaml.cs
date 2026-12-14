using System.Windows;
using AkdagMermerLojistikSistemi.data;

namespace AkdagMermerLojistikSistemi
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DbInitializer.VeritabaniniKur();
        }
    }
}