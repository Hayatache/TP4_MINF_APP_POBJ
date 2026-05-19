using System;
using System.Windows.Forms;
using System.IO.Ports;
using System.Threading;
using System.Text;
using System.Drawing;

namespace AppCsTp2Pwm
{
    public partial class Form1 : Form
    {

        // Message TX affiché/envoyé
        string MessageTX;

        // Pas d'incrément pour offset et amplitude
        const int step_offset_amp = 100;

        // Pas d'incrément pour la fréquence
        const int step_freq = 20;

        // Delegate utilisé pour mettre à jour l'interface graphique
        // depuis le thread de réception série
        public delegate void ReceiverD();

        // Instance du delegate
        public ReceiverD myDelegate;

        // Compteur du nombre d'envois effectués
        private int m_SendCount = 0;

        // Caractère de début de trame ('!')
        private const byte stx = 0x21;

        // Objet contenant les données du signal à envoyer
        private SendSignal signal = new SendSignal();

        // Indique si la sauvegarde doit être demandée
        private bool btSaveValue = false;

        // Etat actuel du mode sauvegarde
        private bool isSaveMode_On_Or_Off = false;

        public Form1()
        {
            // Initialise les composants graphiques
            InitializeComponent();

            // Récupère tous les ports COM disponibles
            string[] ports = SerialPort.GetPortNames();

            // Ajoute les ports dans la ComboBox
            cboPortNames.Items.AddRange(ports);

            // Sélectionne automatiquement le premier port disponible
            if (ports.Length > 0)
                cboPortNames.SelectedIndex = 0;

            // Nettoie la liste des données reçues
            Input_Data.Items.Clear();

            // Associe la méthode d'affichage RX au delegate
            myDelegate = new ReceiverD(DispInListRxData);
        }

        // ---------------------------------------------------------
        // Affiche un message TX dans la ListBox
        // Garde uniquement les 10 derniers messages
        // ---------------------------------------------------------
        void DispTxMess(string message)
        {
            Output_Data.Items.Add(message);

            // Supprime le plus ancien message si plus de 10 éléments
            if (Output_Data.Items.Count > 10)
                Output_Data.Items.RemoveAt(0);
        }

        // ---------------------------------------------------------
        // Prépare la trame à envoyer
        // Récupère les valeurs depuis l'interface graphique
        // ---------------------------------------------------------
        void ComposeMessage()
        {
            // Forme du signal sélectionnée
            signal.FormeIndex = Shape.SelectedIndex;

            // Fréquence du signal
            signal.Frequence = Convert.ToUInt16(Frequency.Value);

            // Amplitude du signal
            signal.Amplitude = Convert.ToUInt16(Amplitude.Value);

            // Offset du signal
            signal.Offset = Convert.ToInt16(Offset.Value);

            // Etat du mode sauvegarde
            signal.Sauvegarde = btSaveValue;

            // Génère la trame ASCII complète
            string message = signal.CoderTrame();

            // Affiche la trame dans la zone TX
            DispTxMess(message);

            // Stocke le message TX
            MessageTX = message;
        }

        // ---------------------------------------------------------
        // Envoie la trame sur le port série
        // ---------------------------------------------------------
        void SendMessage(int count)
        {
            // Vérifie que le port série est ouvert
            if (serialPort1.IsOpen)
            {
                // Prépare la trame
                ComposeMessage();

                try
                {
                    // Associe le port série à l'objet signal
                    signal.PortSerie = serialPort1;

                    // Envoie du signal
                    int resultat = signal.EnvoyerSignal();
                }
                catch (Exception ex)
                {
                    // Affiche l'erreur d'envoi
                    MessageBox.Show(ex.ToString(),
                                    "Erreur à l'envoi !",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    // Stoppe l'envoi automatique
                    timer1.Stop();

                    // Vide les buffers série
                    serialPort1.DiscardInBuffer();
                    serialPort1.DiscardOutBuffer();
                }
            }
            else
            {
                // Message d'erreur si le port n'est pas ouvert
                MessageBox.Show("Port non ouvert",
                                "Erreur",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                // Stoppe le timer
                timer1.Stop();
            }
        }

        // ---------------------------------------------------------
        // Ouvre ou ferme le port série
        // ---------------------------------------------------------
        private void btOpenClose_Click(object sender, EventArgs e)
        {
            // Si le port est fermé
            if (!serialPort1.IsOpen)
            {
                // Sélection du port COM choisi
                serialPort1.PortName = (string)cboPortNames.SelectedItem;

                try
                {
                    // Ouverture du port série
                    serialPort1.Open();

                    // Mise à jour du texte du bouton
                    btOpenClose.Text = "Close";

                    // Active la zone TX
                    gbTx.Enabled = true;

                    // Empêche le changement de port
                    cboPortNames.Enabled = false;
                }
                catch (Exception ex)
                {
                    // Affiche l'erreur d'ouverture
                    MessageBox.Show(ex.ToString(),
                                    "Erreur à l'ouverture du port !",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
            else
            {
                // Fermeture du port série
                serialPort1.Close();

                // Mise à jour de l'interface
                btOpenClose.Text = "Open";
                gbTx.Enabled = false;
                cboPortNames.Enabled = true;

                // Arrêt de l'envoi automatique
                timer1.Stop();
            }
        }

        // ---------------------------------------------------------
        // Fonction appelée automatiquement lors de la réception
        // de données sur le port série
        // ---------------------------------------------------------
        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            // Exécute la fonction RX dans le thread UI
            Input_Data.BeginInvoke(myDelegate);
        }

        // ---------------------------------------------------------
        // Lit et affiche les données reçues
        // ---------------------------------------------------------
        public void DispInListRxData()
        {
            // Buffer de réception
            byte[] buffer = new byte[1024];

            // Nombre d'octets lus
            int bytesRead = 0;

            // Index utilisé pour construire la trame
            int indexTrame = 0;

            // Tableau contenant la trame RX
            byte[] RxMess = new byte[30];

            // Message RX final converti en ASCII
            string RxMessage = "";

            try
            {
                // Lecture des données reçues
                bytesRead = serialPort1.Read(buffer, 0, buffer.Length);

                // Vérifie qu'il y a des données
                if (bytesRead > 0)
                {
                    // Recherche du caractère de début de trame '!'
                    int startIndex = Array.IndexOf(buffer, stx, 0, bytesRead);

                    // Si le caractère de début est trouvé
                    if (startIndex >= 0)
                    {
                        // Copie les caractères jusqu'au '#'
                        for (int i = startIndex;
                             i < bytesRead && buffer[i] != '#';
                             i++)
                        {
                            RxMess[indexTrame++] = buffer[i];
                        }

                        // Ajoute le caractère de fin '#'
                        if (indexTrame < RxMess.Length)
                        {
                            RxMess[indexTrame++] = (byte)'#';
                        }

                        // Conversion du tableau d'octets en chaîne ASCII
                        RxMessage = Encoding.ASCII.GetString(RxMess,
                                                             0,
                                                             indexTrame);

                        // Ajoute le message dans la liste RX
                        Input_Data.Items.Add(RxMessage);

                        // Garde uniquement les 10 derniers messages
                        if (Input_Data.Items.Count > 10)
                        {
                            Input_Data.Items.RemoveAt(0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Affiche l'erreur de réception
                MessageBox.Show(ex.Message,
                                "Erreur lors de la réception",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------
        // Bouton d'envoi unique
        // ---------------------------------------------------------
        private void btSend_Click(object sender, EventArgs e)
        {
            // Réinitialise le compteur
            m_SendCount = 0;

            // Envoie la trame
            SendMessage(m_SendCount);

            // Arrête le timer si actif
            if (timer1.Enabled)
            {
                timer1.Stop();
            }
        }

        // ---------------------------------------------------------
        // Fonction appelée périodiquement par le timer
        // Permet l'envoi automatique
        // ---------------------------------------------------------
        private void timer1_Tick(object sender, EventArgs e)
        {
            // Vérifie que le port est toujours ouvert
            if (serialPort1.IsOpen)
            {
                // Incrémente le compteur
                m_SendCount++;

                // Envoie une nouvelle trame
                SendMessage(m_SendCount);
            }
            else
            {
                // Mise à jour de l'interface si le port est fermé
                btOpenClose.Text = "Open";
                gbTx.Enabled = false;
            }
        }

        #region Shhhh2
        /*
        private void button1_Click(object sender, EventArgs e)
        {
        }*/
        #endregion

        #region Shhhh
        /*
        private void button1_Click_1(object sender, EventArgs e)
        {
        }*/
        #endregion

        // ---------------------------------------------------------
        // Active ou désactive l'envoi continu
        // ---------------------------------------------------------
        private void Send_Cycle_Bt_Click(object sender, EventArgs e)
        {
            // Si le timer est actif
            if (timer1.Enabled)
            {
                // Stoppe l'envoi automatique
                timer1.Stop();

                // Mise à jour du texte du bouton
                button1.Text = " Non Continue " +
                               Environment.NewLine +
                               "[appuyez pour envoie continue]";
            }
            else
            {
                // Intervalle du timer en millisecondes
                timer1.Interval = 25;

                // Réinitialise le compteur
                m_SendCount = 0;

                // Démarre l'envoi automatique
                timer1.Start();

                // Mise à jour du texte du bouton
                button1.Text = "Envoie Continue" +
                               Environment.NewLine +
                               "[appuyez pour stopper l'envoie continue]";
            }
        }

        // ---------------------------------------------------------
        // Active ou désactive la sauvegarde
        // ---------------------------------------------------------
        private void Save_Bt_Click(object sender, EventArgs e)
        {
            // Si la sauvegarde est désactivée
            if (!isSaveMode_On_Or_Off)
            {
                // Active la sauvegarde
                btSaveValue = true;
                isSaveMode_On_Or_Off = true;

                // Mise à jour du texte
                btSave.Text = "Will save";
            }
            else
            {
                // Désactive la sauvegarde
                btSaveValue = false;
                isSaveMode_On_Or_Off = false;

                // Mise à jour du texte
                btSave.Text = "Won't save";
            }
        }

        // ---------------------------------------------------------
        // Fonction appelée lors de la fermeture de l'application
        // ---------------------------------------------------------
        private void CLose_Form1(object sender, FormClosingEventArgs e)
        {
            // Stoppe le timer
            timer1.Stop();

            try
            {
                // Désactive le contrôle matériel
                serialPort1.Handshake = Handshake.None;

                // Désactive DTR et RTS
                serialPort1.DtrEnable = false;
                serialPort1.RtsEnable = false;

                // Désabonne l'évènement RX
                serialPort1.DataReceived -= serialPort1_DataReceived;

                // Petite attente pour éviter les erreurs de fermeture
                Thread.Sleep(200);

                // Vérifie que le port est ouvert
                if (serialPort1.IsOpen)
                {
                    // Vide les buffers
                    serialPort1.DiscardInBuffer();
                    serialPort1.DiscardOutBuffer();

                    // Ferme le port
                    serialPort1.Close();
                }
            }
            catch (Exception ex)
            {
                // Affiche l'erreur de fermeture
                MessageBox.Show(ex.ToString(),
                                "Erreur à la fermeture du port ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------
        // Arrondi la fréquence selon le pas défini
        // ---------------------------------------------------------
        private void Frequency_Value_Changed(object sender, EventArgs e)
        {
            Frequency.Value = RoundToStep(Frequency.Value, step_freq);
        }

        // ---------------------------------------------------------
        // Arrondi l'amplitude selon le pas défini
        // ---------------------------------------------------------
        private void Amplitude_Value_Changed(object sender, EventArgs e)
        {
            Amplitude.Value = RoundToStep(Amplitude.Value,
                                          step_offset_amp);
        }

        // ---------------------------------------------------------
        // Arrondi l'offset selon le pas défini
        // ---------------------------------------------------------
        private void Offset_Value_Changed(object sender, EventArgs e)
        {
            Offset.Value = RoundToStep(Offset.Value,
                                       step_offset_amp);
        }

        // ---------------------------------------------------------
        // Arrondit une valeur selon un pas donné
        // Exemple :
        // value = 245 et step = 100
        // résultat = 200
        // ---------------------------------------------------------
        private decimal RoundToStep(decimal value, decimal step)
        {
            return Math.Round(value / step) * step;
        }
    }

}
