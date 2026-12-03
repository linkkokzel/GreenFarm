using System.Windows;
using System.Windows.Controls;

namespace GreenFarm;

public sealed class HarvestDialog : Window
{
    private readonly TextBox _planting = new() { Text="1" };
    private readonly DatePicker _date = new() { SelectedDate=DateTime.Today };
    private readonly TextBox _quantity = new() { Text="1" };
    private readonly TextBox _quality = new() { Text="Хорошее" };
    private readonly TextBox _notes = new();
    public int PlantingId { get; private set; }
    public DateTime HarvestDate { get; private set; }
    public decimal QuantityKg { get; private set; }
    public string Quality { get; private set; } = "";
    public string Notes { get; private set; } = "";

    public HarvestDialog()
    {
        Title="Регистрация сбора урожая"; Width=440; Height=420;
        WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var panel=new StackPanel{Margin=new Thickness(14)};
        AddField(panel,"ID посадки",_planting);
        AddField(panel,"Дата сбора",_date);
        AddField(panel,"Количество, кг",_quantity);
        AddField(panel,"Качество",_quality);
        AddField(panel,"Примечание",_notes);
        var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        var ok=new Button{Content="Зарегистрировать",IsDefault=true};
        var cancel=new Button{Content="Отмена",IsCancel=true};
        ok.Click+=(_,_)=> {
            if(!int.TryParse(_planting.Text,out var id) || id<=0 ||
               !decimal.TryParse(_quantity.Text,out var kg) || kg<=0 || _date.SelectedDate is null ||
               string.IsNullOrWhiteSpace(_quality.Text))
            {
                MessageBox.Show("Проверь ID посадки, дату, положительную массу и качество.");
                return;
            }
            PlantingId=id; HarvestDate=_date.SelectedDate.Value; QuantityKg=kg;
            Quality=_quality.Text.Trim(); Notes=_notes.Text.Trim(); DialogResult=true;
        };
        buttons.Children.Add(ok); buttons.Children.Add(cancel); panel.Children.Add(buttons);
        Content=panel;
    }
    private static void AddField(Panel panel,string label,Control control)
    {
        panel.Children.Add(new TextBlock{Text=label,Margin=new Thickness(2,7,2,2)});
        control.Margin=new Thickness(2); panel.Children.Add(control);
    }
}
