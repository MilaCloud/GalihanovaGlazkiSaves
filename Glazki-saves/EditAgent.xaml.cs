using Microsoft.Win32;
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
    /// Логика взаимодействия для EditAgent.xaml
    /// </summary>
    public partial class EditAgent : Page
    {
        private Agent currentAgent;
        public EditAgent(Agent agent)
        {
            InitializeComponent();
            if (agent == null)
            {
                currentAgent = new Agent();
                DataContext = currentAgent;
            }
            else
            {
                currentAgent = agent;
                DataContext = currentAgent;
                ComboBoxType.SelectedIndex = currentAgent.AgentTypeID - 1;
            }

        }


        private void ChangePictureBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog myOpenFileDialog = new OpenFileDialog();

            if (myOpenFileDialog.ShowDialog() == true)
            {
                currentAgent.Logo = myOpenFileDialog.FileName;
                LogoImage.Source = new BitmapImage(new Uri(myOpenFileDialog.FileName));
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(currentAgent.Title)) errors.AppendLine("Укажите наименование агента");
            if (string.IsNullOrWhiteSpace(currentAgent.Address)) errors.AppendLine("Укажите адрес агента");
            if (string.IsNullOrWhiteSpace(currentAgent.DirectorName)) errors.AppendLine("Укажите ФИО директора");
            if (ComboBoxType.SelectedItem == null) errors.AppendLine("Укажите тип агента");
            else
            {
                // Сохраняем выбранный тип в currentAgent
                currentAgent.AgentTypeID = ComboBoxType.SelectedIndex + 1;
            }

            if (string.IsNullOrWhiteSpace(currentAgent.Priority.ToString())) errors.AppendLine("Укажите приоритет агента");
            else if (currentAgent.Priority <= 0) errors.AppendLine("Укажите положительный приоритет агента");
            if (string.IsNullOrWhiteSpace(currentAgent.INN) || currentAgent.INN.Length > 12) errors.AppendLine("Укажите ИНН агента");
            if (string.IsNullOrWhiteSpace(currentAgent.KPP) || currentAgent.KPP.Length > 12) errors.AppendLine("Укажите КПП агента");

            // Проверка телефона
            if (string.IsNullOrWhiteSpace(currentAgent.Phone))
            {
                errors.AppendLine("Укажите телефон агента");
            }
            else
            {
                string ph = currentAgent.Phone.Replace("(", "").Replace(")", "").Replace("-", "").Replace("+", "").Replace(" ", "");

                if (((ph.Length > 0 && (ph[0] == '9' || ph[0] == '4' || ph[0] == '8')) && ph.Length != 11) ||
                    (ph.Length > 0 && ph[0] == '3' && ph.Length != 12))
                {
                    errors.AppendLine("Укажите правильно телефон агента");
                }
            }

            if (string.IsNullOrWhiteSpace(currentAgent.Email))
            {
                errors.AppendLine("Укажите почту агента");
            }
            else
            {
                if (!currentAgent.Email.Contains("@") || !currentAgent.Email.Contains(".")) errors.AppendLine("Укажите правильно почту агента");
            }

            // Если есть ошибки, показываем их
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибки валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Добавить в контекст текущие значения нового агента
            if (currentAgent.ID == 0)
                GalihanovaEyesEntities.GetContext().Agent.Add(currentAgent);

            // Сохранить изменения, если никаких ошибок не возникло
            try
            {
                GalihanovaEyesEntities.GetContext().SaveChanges();
                MessageBox.Show("Информация сохранена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                if (Manager.MainFrame.Content is AgentsPage agentsPage)
                {
                    agentsPage.RefreshAgents();
                }
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            // Подтверждение удаления
            MessageBoxResult result = MessageBox.Show($"Вы действительно хотите удалить агента \"{currentAgent.Title}\"?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Проверка на наличие связанных продаж (реализация продукции)
                    if (currentAgent.ProductSale.Any())
                    {
                        MessageBox.Show("Невозможно удалить агента, так как у него есть информация о реализации продукции.","Удаление запрещено",MessageBoxButton.OK,MessageBoxImage.Warning);
                        return;
                    }

                    if (currentAgent.ID == 0)
                    {
                        MessageBox.Show("Нельзя удалить агента, который еще не сохранен в базе данных.");
                        return;
                    }

                    // Загрузка связанных данных для проверки
                    GalihanovaEyesEntities.GetContext().Entry(currentAgent).Collection(a => a.AgentPriorityHistory).Load();
                    GalihanovaEyesEntities.GetContext().Entry(currentAgent).Collection(a => a.Shop).Load();

                    // Удаление истории изменения приоритета, если есть
                    if (currentAgent.AgentPriorityHistory.Any())
                    {
                        GalihanovaEyesEntities.GetContext().AgentPriorityHistory.RemoveRange(currentAgent.AgentPriorityHistory);
                    }

                    // Удаление информации о точках продаж, если есть
                    if (currentAgent.Shop.Any())
                    {
                        GalihanovaEyesEntities.GetContext().Shop.RemoveRange(currentAgent.Shop);
                    }

                    // Удаление агента
                    GalihanovaEyesEntities.GetContext().Agent.Remove(currentAgent);
                    GalihanovaEyesEntities.GetContext().SaveChanges();

                    MessageBox.Show("Агент удален","Удаление завершено",MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновление списка и возврат к списку агентов
                    if (Manager.MainFrame.Content is AgentsPage agentsPage)
                    {
                        agentsPage.RefreshAgents();
                    }
                    Manager.MainFrame.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении");
                }
            }
        }
    }

}
