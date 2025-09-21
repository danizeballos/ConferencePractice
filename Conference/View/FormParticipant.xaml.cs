using Controller;
using Model.Entities;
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
using System.Windows.Shapes;

namespace Conference.View
{
    public partial class FormParticipant : Window
    {
        #region Fields & Properties

        ParticipantController participantController = new ParticipantController();

        #endregion



        #region Constructors

        public FormParticipant()
        {
            InitializeComponent();
            GetParticipants();
        }

        #endregion



        #region Events

        private void dgParticipant_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            DataGridRow row = (DataGridRow)dataGrid.ItemContainerGenerator.ContainerFromIndex(dataGrid.SelectedIndex);
            Participant participant = row.DataContext as Participant;
            FormParticipantAddEdit form = new FormParticipantAddEdit(this, participant.Id);
            form.ShowDialog();
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            GetParticipants(txtSearch.Text);
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            FormParticipantAddEdit formParticipantAddEdit = new FormParticipantAddEdit(this);
            formParticipantAddEdit.ShowDialog();
        }

        private void btn_Edit(object sender, RoutedEventArgs e)
        {
            Participant selectedParticipant = (sender as FrameworkElement).DataContext as Participant;
            FormParticipantAddEdit formParticipantAddEdit = new FormParticipantAddEdit(this, selectedParticipant.Id);
            formParticipantAddEdit.ShowDialog();
        }

        private void btn_Delete(object sender, RoutedEventArgs e)
        {
            Participant selectedParticipant = (sender as FrameworkElement).DataContext as Participant;
            if (MessageBox.Show("¿Está seguro que desea eliminar al participante: " + selectedParticipant.FirstName + " " + selectedParticipant.LastName + "?", "Eliminar", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                participantController.Delete(selectedParticipant.Id);
                GetParticipants();
            }
        }

        #endregion



        #region Others

        public void GetParticipants(string criteria=null)
        {
            if (string.IsNullOrEmpty(criteria))
                dgParticipant.ItemsSource = participantController.GetAll();
            else
                dgParticipant.ItemsSource = participantController.GetAll(criteria);
            lblInfo.Content = dgParticipant.Items.Count + " Registros Encontrados";
        }

        #endregion
    }
}
