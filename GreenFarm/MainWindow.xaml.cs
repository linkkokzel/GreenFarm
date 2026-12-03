using System.Data;
using System.Windows;
using System.Windows.Controls;
using GreenFarm.Models;
using GreenFarm.Services;

namespace GreenFarm;

public partial class MainWindow : Window
{
    private readonly DatabaseService _db;
    private readonly Dictionary<string,DataGrid> _grids = new();

    public MainWindow()
    {
        InitializeComponent();
        var connection = ReadConnectionString();
        _db = new DatabaseService(connection);
        var hosts = new Dictionary<string,Grid>
        {
            ["greenhouses"]=GreenhousesHost,["plots"]=PlotsHost,["crops"]=CropsHost,
            ["plantings"]=PlantingsHost,["resource_usage"]=ResourcesHost,["harvests"]=HarvestsHost
        };
        foreach (var d in TableDefinition.All) BuildTableTab(hosts[d.Key],d);
        BuildReportTab();
        Loaded += async (_,_) => await RefreshAllAsync();
    }

    private static string ReadConnectionString()
    {
        var path = Path.Combine(AppContext.BaseDirectory,"appsettings.local.json");
        if (!File.Exists(path))
            path = Path.Combine(Directory.GetCurrentDirectory(),"GreenFarm","appsettings.local.json");
        if (!File.Exists(path))
            path = Path.Combine(Directory.GetCurrentDirectory(),"appsettings.local.json");
        if (File.Exists(path))
        {
            using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(path));
            return doc.RootElement.GetProperty("ConnectionString").GetString()!;
        }
        return @"Server=(localdb)\MSSQLLocalDB;Database=GreenFarmDb;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    private void BuildTableTab(Grid host, TableDefinition d)
    {
        var layout = new DockPanel();
        var bar = new StackPanel { Orientation=Orientation.Horizontal };
        var search = new TextBox { Width=260, Margin=new Thickness(4), VerticalContentAlignment=VerticalAlignment.Center };
        search.ToolTip = "Поиск по отображаемым данным";
        var grid = new DataGrid();
        _grids[d.Key]=grid;
        var add = new Button { Content="Добавить" };
        var edit = new Button { Content="Изменить" };
        var delete = new Button { Content="Удалить" };
        var refresh = new Button { Content="Обновить" };
        bar.Children.Add(add); bar.Children.Add(edit); bar.Children.Add(delete);
        if (d.Key == "harvests")
        {
            var registerHarvest = new Button { Content="Регистрация сбора (транзакция)" };
            registerHarvest.Click += async (_,_) =>
            {
                var dialog = new HarvestDialog { Owner=this };
                if (dialog.ShowDialog() != true) return;
                try
                {
                    await _db.RegisterHarvestAsync(dialog.PlantingId, dialog.HarvestDate,
                        dialog.QuantityKg, dialog.Quality, dialog.Notes);
                    await RefreshAsync(d);
                    await RefreshAsync(TableDefinition.All.First(x=>x.Key=="plantings"));
                    StatusText.Text="Сбор урожая зарегистрирован; посадка переведена в статус «Завершена».";
                }
                catch(Exception ex) { ShowError(ex); }
            };
            bar.Children.Add(registerHarvest);
        }
        bar.Children.Add(new TextBlock{Text="Поиск:",VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(12,0,2,0)});
        bar.Children.Add(search); bar.Children.Add(refresh);
        DockPanel.SetDock(bar,Dock.Top); layout.Children.Add(bar); layout.Children.Add(grid); host.Children.Add(layout);

        search.TextChanged += (_,_) =>
        {
            if (grid.ItemsSource is DataView view)
                view.RowFilter = string.IsNullOrWhiteSpace(search.Text) ? "" :
                    string.Join(" OR ", view.Table.Columns.Cast<DataColumn>().Where(c=>c.DataType==typeof(string) || c.DataType==typeof(int) || c.DataType==typeof(decimal))
                    .Select(c=>$"CONVERT([{c.ColumnName}], 'System.String') LIKE '%{search.Text.Replace("'","''")}%'"));
        };
        refresh.Click += async (_,_) => await RefreshAsync(d);
        add.Click += async (_,_) => await EditRowAsync(d,null);
        edit.Click += async (_,_) =>
        {
            if (grid.SelectedItem is DataRowView row) await EditRowAsync(d,row.Row);
            else MessageBox.Show("Выбери запись в таблице.");
        };
        delete.Click += async (_,_) =>
        {
            if (grid.SelectedItem is not DataRowView row) { MessageBox.Show("Выбери запись."); return; }
            if (MessageBox.Show("Удалить выбранную запись?","Подтверждение",MessageBoxButton.YesNo,MessageBoxImage.Warning)!=MessageBoxResult.Yes) return;
            try { await _db.DeleteAsync(d,Convert.ToInt32(row[0])); await RefreshAsync(d); }
            catch(Exception ex) { ShowError(ex); }
        };
    }

    private async Task EditRowAsync(TableDefinition d, DataRow? row)
    {
        var dialog = new EditDialog(d,row) { Owner=this };
        if (dialog.ShowDialog()!=true) return;
        try { await _db.SaveAsync(d,dialog.Values,row is null ? null : Convert.ToInt32(row[0])); await RefreshAsync(d); }
        catch(Exception ex) { ShowError(ex); }
    }

    private void BuildReportTab()
    {
        var panel=new DockPanel();
        var refresh=new Button{Content="Сформировать отчёт",HorizontalAlignment=HorizontalAlignment.Left};
        var grid=new DataGrid();
        refresh.Click += async (_,_) =>
        {
            try { grid.ItemsSource=(await _db.GetReportAsync()).DefaultView; StatusText.Text="Отчёт сформирован по данным SQL Server."; }
            catch(Exception ex) { ShowError(ex); }
        };
        DockPanel.SetDock(refresh,Dock.Top); panel.Children.Add(refresh); panel.Children.Add(grid); ReportHost.Children.Add(panel);
    }

    private async Task RefreshAllAsync()
    {
        foreach(var d in TableDefinition.All) await RefreshAsync(d);
        StatusText.Text="Подключение выполнено. Данные загружены из SQL Server.";
    }
    private async Task RefreshAsync(TableDefinition d)
    {
        try { _grids[d.Key].ItemsSource=(await _db.GetTableAsync(d)).DefaultView; }
        catch(Exception ex) { StatusText.Text="Ошибка загрузки: "+ex.Message; }
    }
    private void ShowError(Exception ex) => MessageBox.Show(ex.Message,"GreenFarm — ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
}
