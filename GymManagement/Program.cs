using System; using System.Windows.Forms; using GymManagement.Forms;
namespace GymManagement;
internal static class Program { [STAThread] private static void Main() { ApplicationConfiguration.Initialize(); Application.Run(new frmLogin()); } }