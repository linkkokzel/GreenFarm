using System.Data;
using System.Windows;
using System.Windows.Controls;
using GreenFarm.Models;

namespace GreenFarm;

public sealed class EditDialog : Window
{
    public Dictionary<string,string> Values { get; } = new();
    private readonly Dictionary<string,TextBox> _inputs = new();
    private readonly TableDefinition _definition;

    public EditDialog(TableDefinition definition, DataRow? row)
    {
        _definition=definition;
        Title=(row is null ? "Добавление: " : "Изменение: ")+definition.Title;
        Width=520; Height=Math.Min(680,180+definition.Fields.Length*58); WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var root=new DockPanel { Margin=new Thickness(12) };
        var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        var save=new Button{Content="Сохранить",IsDefault=true};
        var cancel=new Button{Content="Отмена",IsCancel=true};
        save.Click+=(_,_)=>{ foreach(var f in _definition.Fields) Values[f]=_inputs[f].Text; DialogResult=true; };
        buttons.Children.Add(save); buttons.Children.Add(cancel); DockPanel.SetDock(buttons,Dock.Bottom); root.Children.Add(buttons);
        var form=new StackPanel();
        for(int i=0;i<definition.Fields.Length;i++)
        {
            var field=definition.Fields[i];
            var label=new TextBlock{Text=definition.Labels[i],Margin=new Thickness(2,7,2,2)};
            var input=new TextBox{MinWidth=300,Padding=new Thickness(5)};
            if(row is not null && row.Table.Columns.Contains(field) && row[field]!=DBNull.Value) input.Text=Convert.ToString(row[field])!;
            else input.Text=field switch { "is_active"=>"1","status"=>"Активна","planting_date" or "planned_harvest_date" or "usage_date" or "harvest_date"=>DateTime.Today.ToString("yyyy-MM-dd"),_=>"" };
            _inputs[field]=input; form.Children.Add(label); form.Children.Add(input);
        }
        var scroll=new ScrollViewer{Content=form,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
        root.Children.Add(scroll); Content=root;
    }
}
