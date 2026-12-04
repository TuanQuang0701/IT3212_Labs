using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BepNhanh.GUI
{
    internal static class Ui
    {
        internal static readonly Color Ink=Color.FromArgb(20,42,38);
        internal static readonly Color Accent=Color.FromArgb(0,104,85);
        internal static void Theme(Form form)
        { form.Font=new Font("Segoe UI",10); form.BackColor=Color.FromArgb(245,248,246);form.ForeColor=Ink; }

        internal static void Run(Action action)
        {
            try { action(); }
            catch(Exception e) { try { BepNhanh.DAL.NhatKyDAL.Record("Thao tác bị từ chối","Ứng dụng",e.Message.Length>500?e.Message.Substring(0,500):e.Message,false); } catch { } MessageBox.Show(e.Message,"Bếp Nhanh",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
        }

        internal static Button Button(Control parent,string title,Action action)
        {
            var button=new Button { Text=title,AutoSize=true,Height=33,FlatStyle=FlatStyle.Flat,BackColor=Accent,ForeColor=Color.White,Padding=new Padding(7,0,7,0) };
            button.FlatAppearance.BorderSize=0;
            button.Click+=(s,e)=>Run(action);
            parent.Controls.Add(button);
            return button;
        }

        internal static TextBox Field(Control parent,string label,int width,bool secret=false)
        {
            parent.Controls.Add(new Label { Text=label,AutoSize=true,Margin=new Padding(3,5,3,0) });
            var box=new TextBox { Width=width,UseSystemPasswordChar=secret };
            parent.Controls.Add(box);return box;
        }

        internal static ComboBox Combo(Control parent,string[] values)
        {
            var box=new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList,Width=185 };
            box.Items.AddRange(values);
            if(box.Items.Count>0)box.SelectedIndex=0;
            parent.Controls.Add(box);return box;
        }

        internal static DataGridView Grid()
        {
            var grid=new DataGridView { Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,
              AllowUserToDeleteRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
              MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,BackgroundColor=Color.White,
              BorderStyle=BorderStyle.None,RowHeadersVisible=false,AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells };
            grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(235,245,240);
            grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
            return grid;
        }

        internal static DataRow Row(DataGridView grid)
        {
            if(grid.CurrentRow?.DataBoundItem is DataRowView item)return item.Row;
            throw new InvalidOperationException("Chọn một dòng trong bảng.");
        }
    }

}
