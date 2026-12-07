using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace GreenFarm;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Day.SelectedDate = DateTime.Today;
        Section.SelectedIndex = 2;
    }

    int Page => Section.SelectedIndex;
    int Id => GridData.SelectedItem is DataRowView row ? Convert.ToInt32(row[0]) : throw new InvalidOperationException("Сначала выберите строку в таблице.");
    string NameValue(string text) => string.IsNullOrWhiteSpace(text) || text.Trim().Length > 100
        ? throw new InvalidOperationException("Введите название от 1 до 100 символов.")
        : text.Trim();
    int Number(string text) => int.TryParse(text, out int n) && n > 0
        ? n
        : throw new InvalidOperationException("Введите положительный ID.");
    decimal Amount(string text) => decimal.TryParse(text, out decimal n) && n > 0 && n <= 99999999.99m && decimal.Round(n, 2) == n
        ? n
        : throw new InvalidOperationException("Введите положительное число (до двух знаков после запятой).");
    DateTime Date => Day.SelectedDate ?? throw new InvalidOperationException("Выберите дату.");

    void Safe(Action action)
    {
        try
        {
            action();
        }
        catch (InvalidOperationException e)
        {
            Status.Text = e.Message;
        }
        catch (Microsoft.Data.SqlClient.SqlException e)
        {
            Status.Text = e.Number switch
            {
                547 => "Нельзя выполнить действие: проверьте связанные записи.",
                2601 or 2627 => "Такая запись уже существует или участок уже занят активной посадкой.",
                50001 => "Посадка неактивна или дата операции неверна.",
                _ => "Ошибка SQL Server. Проверьте подключение и введённые данные."
            };
        }
        catch (Exception)
        {
            Status.Text = "Не удалось выполнить операцию. Проверьте введённые данные.";
        }
    }

    void SetFieldVisibility(bool showA, bool showB, bool showC, bool showDate, bool showResource)
    {
        FieldAContainer.Visibility = showA ? Visibility.Visible : Visibility.Collapsed;
        FieldBContainer.Visibility = showB ? Visibility.Visible : Visibility.Collapsed;
        FieldCContainer.Visibility = showC ? Visibility.Visible : Visibility.Collapsed;
        FieldDateContainer.Visibility = showDate ? Visibility.Visible : Visibility.Collapsed;
        FieldResourceContainer.Visibility = showResource ? Visibility.Visible : Visibility.Collapsed;

        A.IsEnabled = showA;
        B.IsEnabled = showB;
        C.IsEnabled = showC;
        Day.IsEnabled = showDate;
        ResourceType.IsEnabled = showResource;
    }

    void ClearInputs()
    {
        A.Clear();
        B.Clear();
        C.Clear();
        Day.SelectedDate = DateTime.Today;
        ResourceType.SelectedIndex = 0;
    }

    void ConfigureSection()
    {
        switch (Page)
        {
            case 0: // Теплицы
                SearchLabel.Text = "Поиск";
                FilterLabel.Text = "Фильтр";
                Hint.Text = "Раздел показывает список теплиц. Можно добавлять, изменять и удалять названия теплиц.";
                LabelA.Text = "Название теплицы";
                SetFieldVisibility(showA: true, showB: false, showC: false, showDate: false, showResource: false);
                Search.IsEnabled = false;
                Filter.IsEnabled = false;
                Add.Content = "Добавить теплицу";
                Edit.Content = "Изменить выбранную теплицу";
                Delete.Content = "Удалить выбранную теплицу";
                Add.IsEnabled = true;
                Edit.IsEnabled = true;
                Delete.IsEnabled = true;
                break;

            case 1: // Участки
                SearchLabel.Text = "Поиск";
                FilterLabel.Text = "Фильтр";
                Hint.Text = "Раздел показывает участки теплиц. Для добавления укажи название участка, ID теплицы и площадь.";
                LabelA.Text = "Название участка";
                LabelB.Text = "ID теплицы";
                LabelC.Text = "Площадь участка";
                SetFieldVisibility(showA: true, showB: true, showC: true, showDate: false, showResource: false);
                Search.IsEnabled = false;
                Filter.IsEnabled = false;
                Add.Content = "Добавить участок";
                Edit.Content = "Изменить выбранный участок";
                Delete.Content = "Удалить выбранный участок";
                Add.IsEnabled = true;
                Edit.IsEnabled = true;
                Delete.IsEnabled = true;
                break;

            case 2: // Культуры
                SearchLabel.Text = "Поиск по названию культуры";
                FilterLabel.Text = "Фильтр";
                Hint.Text = "Раздел показывает культуры. Здесь удобно искать, добавлять, редактировать и удалять культуры.";
                LabelA.Text = "Название культуры";
                SetFieldVisibility(showA: true, showB: false, showC: false, showDate: false, showResource: false);
                Search.IsEnabled = true;
                Filter.IsEnabled = false;
                Add.Content = "Добавить культуру";
                Edit.Content = "Изменить выбранную культуру";
                Delete.Content = "Удалить выбранную культуру";
                Add.IsEnabled = true;
                Edit.IsEnabled = true;
                Delete.IsEnabled = true;
                break;

            case 3: // Посадки
                SearchLabel.Text = "Поиск по названию культуры";
                FilterLabel.Text = "Фильтр по статусу";
                Hint.Text = "Раздел показывает посадки. Для добавления выбери ID участка, ID культуры и дату посадки.";
                LabelA.Text = "ID участка";
                LabelB.Text = "ID культуры";
                LabelDate.Text = "Дата посадки";
                SetFieldVisibility(showA: true, showB: true, showC: false, showDate: true, showResource: false);
                Search.IsEnabled = true;
                Filter.IsEnabled = true;
                Add.Content = "Добавить посадку";
                Edit.Content = "Изменение не используется";
                Delete.Content = "Удаление не используется";
                Add.IsEnabled = true;
                Edit.IsEnabled = false;
                Delete.IsEnabled = false;
                break;

            case 4: // Расход ресурсов
                SearchLabel.Text = "Поиск";
                FilterLabel.Text = "Фильтр";
                Hint.Text = "Раздел показывает расход ресурсов. Для добавления укажи ID посадки, количество, дату и тип ресурса.";
                LabelA.Text = "ID посадки";
                LabelB.Text = "Количество";
                LabelDate.Text = "Дата расхода";
                LabelResource.Text = "Тип ресурса";
                SetFieldVisibility(showA: true, showB: true, showC: false, showDate: true, showResource: true);
                Search.IsEnabled = false;
                Filter.IsEnabled = false;
                Add.Content = "Добавить расход";
                Edit.Content = "Изменение не используется";
                Delete.Content = "Удаление не используется";
                Add.IsEnabled = true;
                Edit.IsEnabled = false;
                Delete.IsEnabled = false;
                break;

            case 5: // Урожай
                SearchLabel.Text = "Поиск";
                FilterLabel.Text = "Фильтр";
                Hint.Text = "Раздел показывает сбор урожая. Для добавления укажи ID активной посадки, вес урожая и дату сбора.";
                LabelA.Text = "ID активной посадки";
                LabelB.Text = "Вес урожая (кг)";
                LabelDate.Text = "Дата сбора";
                SetFieldVisibility(showA: true, showB: true, showC: false, showDate: true, showResource: false);
                Search.IsEnabled = false;
                Filter.IsEnabled = false;
                Add.Content = "Собрать урожай";
                Edit.Content = "Изменение не используется";
                Delete.Content = "Удаление не используется";
                Add.IsEnabled = true;
                Edit.IsEnabled = false;
                Delete.IsEnabled = false;
                break;

            case 6: // Отчёт
                SearchLabel.Text = "Поиск";
                FilterLabel.Text = "Фильтр";
                Hint.Text = "Раздел показывает итоговый отчёт по культурам: урожайность и расход ресурсов.";
                SetFieldVisibility(showA: false, showB: false, showC: false, showDate: false, showResource: false);
                Search.IsEnabled = false;
                Filter.IsEnabled = false;
                Add.Content = "Добавление недоступно";
                Edit.Content = "Изменение недоступно";
                Delete.Content = "Удаление недоступно";
                Add.IsEnabled = false;
                Edit.IsEnabled = false;
                Delete.IsEnabled = false;
                break;
        }
    }

    void LoadData()
    {
        if (Page < 0) return;

        var t = Page switch
        {
            2 => Db.Read(Farm.Queries[Page], "%" + Search.Text + "%"),
            3 => Db.Read(Farm.Queries[Page], "%" + Search.Text + "%", Filter.SelectedIndex == 0 ? -1 : Filter.SelectedIndex == 1 ? 1 : 0),
            _ => Db.Read(Farm.Queries[Page])
        };

        GridData.ItemsSource = t.DefaultView;
        Status.Text = t.Rows.Count == 0 ? "Нет результатов." : "Готово. Записей: " + t.Rows.Count;
    }

    void SectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (GridData == null || Page < 0) return;
        ClearInputs();
        ConfigureSection();
        Safe(LoadData);
    }

    void RefreshClick(object sender, RoutedEventArgs e) => Safe(LoadData);

    void RowChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Page < 0 || Page > 2 || GridData.SelectedItem is not DataRowView r) return;

        A.Text = r[1].ToString();

        if (Page == 1)
        {
            C.Text = r[3].ToString();
            B.Clear();
        }
    }

    void AddClick(object sender, RoutedEventArgs e) => Safe(() =>
    {
        switch (Page)
        {
            case 0: Farm.AddGreenhouse(NameValue(A.Text)); break;
            case 1: Farm.AddPlot(NameValue(A.Text), Number(B.Text), Amount(C.Text)); break;
            case 2: Farm.AddCrop(NameValue(A.Text)); break;
            case 3: Farm.Plant(Number(A.Text), Number(B.Text), Date); break;
            case 4: Farm.Resource(Number(A.Text), Date, ((ComboBoxItem)ResourceType.SelectedItem).Content.ToString()!, Amount(B.Text)); break;
            case 5: Farm.Harvest(Number(A.Text), Date, Amount(B.Text)); break;
            default: return;
        }

        LoadData();
        Status.Text = "Операция выполнена успешно.";
        ClearInputs();
    });

    void EditClick(object sender, RoutedEventArgs e) => Safe(() =>
    {
        int id = Id;
        switch (Page)
        {
            case 0: Farm.EditGreenhouse(NameValue(A.Text), id); break;
            case 1: Farm.EditPlot(NameValue(A.Text), Number(B.Text), Amount(C.Text), id); break;
            case 2: Farm.EditCrop(NameValue(A.Text), id); break;
            default: return;
        }

        LoadData();
        Status.Text = "Изменения сохранены.";
    });

    void DeleteClick(object sender, RoutedEventArgs e) => Safe(() =>
    {
        if (Page > 2) return;
        int id = Id;
        if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

        Farm.DeleteCatalog(Page, id);
        LoadData();
        Status.Text = "Запись удалена.";
    });
}
