using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using wordish_app.Data;
using wordish_app.Models;

namespace wordish_app;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly AppDbContext _db = new AppDbContext();
    
    public MainWindow()
    {
        InitializeComponent();
        _db.Database.EnsureCreated();
        DataContext = null;
        DataContext = _db;
    }

    private void AddSet_Click(object sender, RoutedEventArgs e)
    {
        var title = NewSetTitle.Text.Trim();
        if (string.IsNullOrWhiteSpace(title)) return;

        _db.FlashcardSets.Add(new FlashcardSet() { Title = title });
        _db.SaveChanges();
        
        NewSetTitle.Clear();
        DataContext = null;
        DataContext = _db;
    }
}