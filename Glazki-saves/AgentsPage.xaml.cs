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
        int CountRecords;
        int CountPage;
        int PageIndex = 0;

        List<Agent> CurrentPageList = new List<Agent>();
        List<Agent> TableList;
        public AgentsPage()
        {
            InitializeComponent();
            var currentAgent = GalihanovaEyesEntities.GetContext().Agent.ToList();
            AgentListView.ItemsSource = currentAgent;
            CBSort.SelectedIndex = 0;
            CBTypes.SelectedIndex = 0;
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
            TableList = currentAgent;
            ChangePage(0, 0);
        }

       
        private void ChangePage(int direction, int? selectedPage)
        {
            CurrentPageList.Clear();
            CountRecords = TableList.Count;
            

            if (CountRecords % 10 == 0)
            {
                CountPage = CountRecords / 10;
            }
            else
            {
                CountPage = CountRecords / 10 + 1;
            }

            Boolean Ifupdate = true;

            int max;
            if (selectedPage.HasValue)
            {
                if (selectedPage >= 0 && selectedPage <= CountRecords)
                {
                    PageIndex = (int)selectedPage;
                    max = PageIndex * 10 + 10 < CountRecords ? PageIndex * 10 + 10 : CountRecords;
                    for (int i = PageIndex * 10; i < max; i++)
                    {
                        CurrentPageList.Add(TableList[i]);
                    }
                }
            }
            else
            {
                switch (direction)
                {
                    case 1: //left
                        if (PageIndex > 0)
                        {
                            PageIndex--;
                            max = PageIndex * 10 + 10 < CountRecords ? PageIndex * 10 + 10 : CountRecords;
                            for (int i = PageIndex * 10; i < max; i++)
                            {
                                CurrentPageList.Add(TableList[i]);
                            }
                        }
                        else
                        {
                            Ifupdate = false;
                        }
                            break;
                    case 2: //right
                        if (PageIndex < CountPage - 1)
                        {
                            PageIndex++;
                            max = PageIndex * 10 + 10 < CountRecords ? PageIndex * 10 + 10 : CountRecords;
                            for (int i = PageIndex * 10; i < max; i++)
                            {
                                CurrentPageList.Add(TableList[i]);
                            }
                        }
                        else
                        {
                            Ifupdate = false; 
                        } 
                        break;
                }
                
            }
            if (Ifupdate)
            {
                PageListBox.Items.Clear();
                for (int i = 1; i <= CountPage; i++)
                {
                    PageListBox.Items.Add(i);
                }
                PageListBox.SelectedIndex = PageIndex; // Выделяем текущую страницу

                AgentListView.ItemsSource = CurrentPageList;
                AgentListView.Items.Refresh();
            }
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
            ChangePage(1, null);
        }

        private void RightButton_Click(object sender, RoutedEventArgs e)
        {
            ChangePage(2, null);
        }

        private void PageListBox_MouseUp(object sender, MouseButtonEventArgs e)
        {
            ChangePage(0, Convert.ToInt32(PageListBox.SelectedItem.ToString()) - 1);
        }
    }
}
