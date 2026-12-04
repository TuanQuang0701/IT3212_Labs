using System;
using System.Data;
using System.Windows.Forms;

namespace BepNhanh.GUI
{
    public sealed partial class InputForm : UngDungForm
    {
        public InputForm()
        {
            InitializeComponent();
        }

        internal InputForm(string title) : this()
        {
            Text = title;
        }

        internal TextBox Field(string label,bool secret=false)=>Ui.Field(body,label,425,secret);
        internal ComboBox Choices(string label,DataTable table,string display,string key)
        {
            body.Controls.Add(new Label{Text=label,AutoSize=true});
            var box=Ui.Combo(body,Array.Empty<string>());box.Width=425;box.DisplayMember=display;box.ValueMember=key;box.DataSource=table;
            return box;
        }
        internal ComboBox Choices(string label,string[] values)
        { body.Controls.Add(new Label{Text=label,AutoSize=true});return Ui.Combo(body,values); }
        internal CheckBox Flag(string label,bool value)
        { var box=new CheckBox{Text=label,Checked=value,AutoSize=true};body.Controls.Add(box);return box; }
        internal void Save(Action action) => AcceptButton=Ui.Button(body,"Xác nhận",()=>{action();DialogResult=DialogResult.OK;});
    }
}
