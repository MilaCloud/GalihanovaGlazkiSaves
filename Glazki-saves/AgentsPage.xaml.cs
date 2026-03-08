using System;
using System.Collections.Generic;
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

namespace Glazki_saves
{
    /// <summary>
    /// Логика взаимодействия для AgentsPage.xaml
    /// </summary>
    public partial class AgentsPage : Page
    {
        int currentPage = 0;
        int totalPages = 0;

        List<Agent> CurrentPageList = new List<Agent>();
        List<Agent> AgentsList; //или TableList как в примере
        public AgentsPage()
        {
            InitializeComponent();
            var currentAgent = GalihanovaEyesEntities.GetContext().Agent.ToList();
            AgentListView.ItemsSource = currentAgent;
            CBSort.SelectedIndex = 0;
            CBTypes.SelectedIndex = 0;
            UpdateAgents();

            this.Loaded += AgentsPage_Loaded;
        }

        private void AgentsPage_Loaded(object sender, RoutedEventArgs e)
        {
            // Обновляем данные при каждом отображении страницы
            UpdateAgents();
        }
        private void UpdateAgents()
        {
            var currentAgent = GalihanovaEyesEntities.GetContext().Agent.ToList();
           
            // Фильтрация по типу агента
            if (CBTypes.SelectedIndex > 0)
            {
                string selectedType = (CBTypes.SelectedItem as TextBlock).Text;
                currentAgent = currentAgent.Where(p => p.AgentType.Title == selectedType).ToList();
            }


            //Фильтрация
            if (CBSort.SelectedIndex == 1) //Наименование
            {
                currentAgent = currentAgent.OrderBy(p => p.Title).ToList();
            }
            if (CBSort.SelectedIndex == 2)
            {
                currentAgent = currentAgent.OrderByDescending(p => p.Title).ToList();
            }
            if (CBSort.SelectedIndex == 3) //Скидка
            {
                currentAgent = currentAgent.OrderBy(p => p.Discount).ToList();
            }
            if (CBSort.SelectedIndex == 4)
            {
                currentAgent = currentAgent.OrderByDescending(p => p.Discount).ToList();
            }
            if (CBSort.SelectedIndex == 5) //Приоритет
            {
                currentAgent = currentAgent.OrderBy(p => p.Priority).ToList();
            }
            if (CBSort.SelectedIndex == 6)
            {
                currentAgent = currentAgent.OrderByDescending(p => p.Priority).ToList();
            }


            // Поиск
            string searchText = TBSearch.Text.ToLower();
            string cleanSearchText = new string(searchText.Where(c => char.IsDigit(c)).ToArray()); //Удаляем все кроме цифр

            if (cleanSearchText.StartsWith("8")) cleanSearchText = "7" + cleanSearchText.Substring(1);
            
            currentAgent = currentAgent.Where(p =>
                    (p.Title.ToLower().Contains(searchText)) ||
                    (p.Email.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrEmpty(cleanSearchText) && new string(p.Phone.Where(c => char.IsDigit(c)).ToArray()).Contains(cleanSearchText)))
            .ToList();
            
            AgentListView.ItemsSource = currentAgent;
            AgentsList = currentAgent;

            // Корректировка текущей страницы после удаления
            totalPages = (AgentsList.Count + 10 - 1) / 10;
            if (totalPages == 0) totalPages = 1;

            // Если текущая страница больше не существует (например, после удаления последней записи на последней странице)
            if (currentPage >= totalPages)
            {
                currentPage = Math.Max(0, totalPages - 1);
            }

            ShowCurrentPage();
        }

       public void RefreshAgents()
        {
            currentPage = 0; // Сброс на первую страницу
            UpdateAgents();
        }

        private void ShowCurrentPage()
        {
            if (AgentsList == null) return;
            
            var pageItems = AgentsList.Skip(currentPage * 10).Take(10).ToList();
            //skip - пропускает записиси с предыдущей стр currentPage = 1: пропускает 10 записей 
            //take - берет только 10 первых, то есть размер страницы

            AgentListView.ItemsSource = null;
            AgentListView.ItemsSource = pageItems; //отображение записей текущей стр

            PageListBox.Items.Clear();
            int totalPages = (AgentsList.Count + 10 - 1) / 10;  

            if (totalPages == 0) totalPages = 1; //чтобы не было пустых списков, хотя б  1 стр нужна

            for (int i = 1; i <= totalPages; i++) PageListBox.Items.Add(i); //добавление номеров в лист бокс

            PageListBox.SelectedIndex = currentPage;

            //25 из 35 записей
            //int lastRecord = Math.Min((currentPage + 1) * 10, AgentsList.Count); //номер последней записи на тек-й стр

            //TBCount.Text = lastRecord.ToString();
            //TBAllRecords.Text = " из " + allAgents.Count;
        }
        private void CBTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAgents();
        }

        private void CBSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAgents();
        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateAgents();
        }

        private void LeftButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage > 0)
            {
                currentPage--;
                ShowCurrentPage();
            }
        }

        private void RightButton_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (AgentsList.Count + 10 - 1) / 10;      // (n + pageSize - 1) / pageSize
            if (currentPage < totalPages - 1)
            {
                currentPage++;
                ShowCurrentPage();
            }
        }

        private void PageListBox_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (PageListBox.SelectedItem != null)
            {
                currentPage = (int)PageListBox.SelectedIndex;
                ShowCurrentPage();
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            Agent selectedAgent = AgentListView.SelectedItem as Agent;

            if (selectedAgent != null)
            {
                EditAgent editPage = new EditAgent(selectedAgent);
                NavigationService.Navigate(editPage);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            EditAgent editPage = new EditAgent(null);
            NavigationService.Navigate(editPage);
        }
    }
}
