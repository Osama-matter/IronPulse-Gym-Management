using System.Drawing; using System.Windows.Forms;
namespace GymManagement.Helpers;
public static class Theme
{
 public static readonly Color Navy=ColorTranslator.FromHtml("#1F2A44"); public static readonly Color Orange=ColorTranslator.FromHtml("#FF7A1A"); public static readonly Color LightGray=ColorTranslator.FromHtml("#F4F6FA"); public static readonly Font HeadingFont=new("Segoe UI",18,FontStyle.Bold);
 public static void StyleButton(Button b,bool primary=false){b.BackColor=primary?Orange:Navy;b.ForeColor=Color.White;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.Font=new Font("Segoe UI",9,FontStyle.Bold);b.Cursor=Cursors.Hand;}
 public static void StyleGrid(DataGridView g){g.BackgroundColor=Color.White;g.BorderStyle=BorderStyle.None;g.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;g.SelectionMode=DataGridViewSelectionMode.FullRowSelect;g.ReadOnly=true;g.AllowUserToAddRows=false;g.RowHeadersVisible=false;g.EnableHeadersVisualStyles=false;g.ColumnHeadersDefaultCellStyle.BackColor=Navy;g.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;}
}