using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace up1_wpf_Khokhlov
{
    /// <summary>
    /// Логика взаимодействия для z3.xaml
    /// </summary>
    public partial class z3 : Page
    {
        private Playlist playlist = new Playlist();
        private ObservableCollection<SongViewModel> songViews = new ObservableCollection<SongViewModel>();
        public z3()
        {
            InitializeComponent();
            LvSongs.ItemsSource = songViews;
            UpdateUI();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtAuthor.Text))
            {
                MessageBox.Show("Введите исполнителя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtTitle.Text))
            {
                MessageBox.Show("Введите название песни!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(TxtFilename.Text))
            {
                MessageBox.Show("Введите путь к файлу!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            playlist.AddSong(TxtAuthor.Text, TxtTitle.Text, TxtFilename.Text);
            UpdateUI();
            TxtAuthor.Clear();
            TxtTitle.Clear();
            TxtFilename.Clear();
        }

        private void BtnAddExample_Click(object sender, RoutedEventArgs e)
        {
            playlist.AddSong("The Beatles", "Hey Jude", "C:\\Music\\hey_jude.mp3");
            playlist.AddSong("Queen", "Bohemian Rhapsody", "C:\\Music\\bohemian.mp3");
            playlist.AddSong("Nirvana", "Smells Like Teen Spirit", "C:\\Music\\smells.mp3");
            playlist.AddSong("Michael Jackson", "Billie Jean", "C:\\Music\\billie_jean.mp3");
            playlist.AddSong("ABBA", "Dancing Queen", "C:\\Music\\dancing_queen.mp3");
            UpdateUI();
        }

        private void BtnPrev_Click(object sender, RoutedEventArgs e)
        {
            playlist.Previous();
            UpdateUI();
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            playlist.Next();
            UpdateUI();
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            playlist.GoToStart();
            UpdateUI();
        }

        private void BtnGoTo_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(TxtGoToIndex.Text, out int index) && index >= 1)
            {
                if (playlist.GoToIndex(index - 1))
                {
                    UpdateUI();
                }
                else
                {
                    MessageBox.Show($"Некорректный индекс! Доступно: 1-{playlist.Count}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Введите корректный номер!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (LvSongs.SelectedItem is SongViewModel selected)
            {
                if (MessageBox.Show($"Удалить песню \"{selected.Author} - {selected.Title}\"?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    playlist.RemoveAt(selected.Index - 1);
                    UpdateUI();
                }
            }
            else
            {
                MessageBox.Show("Выберите песню для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            if (playlist.Count > 0)
            {
                if (MessageBox.Show("Очистить весь плейлист?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    playlist.Clear();
                    UpdateUI();
                }
            }
        }
        private void LvSongs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LvSongs.SelectedItem is SongViewModel selected)
            {
                playlist.GoToIndex(selected.Index - 1);
                UpdateUI();
            }
        }
        private void UpdateUI()
        {
            songViews.Clear();
            var allSongs = playlist.GetAllSongs();
            for (int i = 0; i < allSongs.Count; i++)
            {
                songViews.Add(new SongViewModel(allSongs[i], i + 1));
            }
            if (playlist.Count > 0)
            {
                try
                {
                    var current = playlist.CurrentSong();
                    TblCurrentSong.Text = current.GetInfo();
                    TblPosition.Text = $"{playlist.CurrentIndex + 1}/{playlist.Count}";
                }
                catch
                {
                    TblCurrentSong.Text = "Ошибка";
                    TblPosition.Text = "0/0";
                }
            }
            else
            {
                TblCurrentSong.Text = "Нет песен";
                TblPosition.Text = "0/0";
            }
            if (playlist.Count > 0 && playlist.CurrentIndex >= 0)
            {
                var selectedItem = songViews.FirstOrDefault(s => s.Index == playlist.CurrentIndex + 1);
                if (selectedItem != null)
                {
                    LvSongs.SelectedItem = selectedItem;
                    LvSongs.ScrollIntoView(selectedItem);
                }
            }
        }
    }
    public class SongViewModel
    {
        public int Index { get; set; }
        public string Author { get; set; }
        public string Title { get; set; }
        public string Filename { get; set; }

        public SongViewModel(Song song, int index)
        {
            Index = index;
            Author = song.Author;
            Title = song.Title;
            Filename = song.Filename;
        }
    }
}
