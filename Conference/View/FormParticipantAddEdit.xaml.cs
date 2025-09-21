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
    public partial class FormParticipantAddEdit : Window
    {
        #region Fields & properties

        int? id;
        ParticipantController participantController = new ParticipantController();
        FormParticipant participant_nav;

        #endregion



        #region Constructor
        
        public FormParticipantAddEdit(FormParticipant _participant_nav, int? _id = null)
        {
            this.participant_nav = _participant_nav;
            this.id = _id;
            InitializeComponent();
            GetPartipant();
        }

        #endregion



        #region Validators
        
        private bool CheckValidation()
        {
            string errorMessage = string.Empty;
            if (string.IsNullOrEmpty(txtNit.Text))
                errorMessage += "- Nit \n";
            if (string.IsNullOrEmpty(txtFirstName.Text))
                errorMessage += "- Nombre \n";
            if (string.IsNullOrEmpty(txtLastName.Text))
                errorMessage += "- Apellido \n";

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show("Lo siguientes campos son obligatorios \n" + errorMessage, "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            else
                return true;
        }

        #endregion



        #region Events

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CheckValidation() == true)
                {
                    Participant participant = new Participant(txtNit.Text, txtFirstName.Text, txtLastName.Text, txtPhone.Text, txtEmail.Text, txtOcupation.Text, DateTime.Now,
                    true, DateTime.Now, SessionClass.sessionUserID, DateTime.Now, SessionClass.sessionUserID);

                    if (id != null)
                        participant = participantController.GetById(id.Value);

                    if (id == null)
                    {
                        participantController.Create(participant);
                        MessageBox.Show("El participante se creo exitosamente", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        participantController.Update(participant);
                        MessageBox.Show("El participante se actualizo exitosamente", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    participant_nav.GetParticipants();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un error", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        #endregion



        #region Others

        private void GetPartipant()
        {
            if (id != null)
            {
                Participant participant = participantController.GetById(id.Value);
                if (participant != null)
                {
                    txtNit.Text = participant.DocumentNumber;
                    txtFirstName.Text = participant.FirstName;
                    txtLastName.Text = participant.LastName;
                    txtEmail.Text = participant.Email;
                    txtPhone.Text = participant.Phone;
                    txtOcupation.Text = participant.Ocupation;
                }
            }
        }

        #endregion
    }
}
