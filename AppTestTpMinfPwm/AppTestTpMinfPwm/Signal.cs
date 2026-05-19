using System;
using System.IO.Ports;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCsTp2Pwm
{
    // ---------------------------------------------------------
    // Classe de base représentant un signal
    // Contient les paramètres communs :
    // amplitude, fréquence et offset
    // ---------------------------------------------------------
    public class Signal
    {
        // Amplitude du signal
        protected ushort m_amplitude;

        // Fréquence du signal
        protected ushort m_frequence;

        // Offset du signal
        protected short m_offset;

        // Tableau contenant les différents signaux
        protected string[] m_tb_signal;

        // ---------------------------------------------------------
        // Accès au tableau des signaux
        // ---------------------------------------------------------
        public string[] TbSignal
        {
            get => m_tb_signal;
            set => m_tb_signal = value;
        }

        // ---------------------------------------------------------
        // Accès à l’amplitude
        // ---------------------------------------------------------
        public ushort Amplitude
        {
            get => m_amplitude;
            set => m_amplitude = value;
        }

        // ---------------------------------------------------------
        // Accès à la fréquence
        // ---------------------------------------------------------
        public ushort Frequence
        {
            get => m_frequence;
            set => m_frequence = value;
        }

        // ---------------------------------------------------------
        // Accès à l’offset
        // ---------------------------------------------------------
        public short Offset
        {
            get => m_offset;
            set => m_offset = value;
        }

        // ---------------------------------------------------------
        // Fonction virtuelle d’envoi
        // Redéfinie dans les classes dérivées
        // ---------------------------------------------------------
        public virtual int EnvoyerSignal()
        {
            return 0;
        }

        // ---------------------------------------------------------
        // Fonction virtuelle de réception
        // Redéfinie dans les classes dérivées
        // ---------------------------------------------------------
        public virtual int ReceptionSignal()
        {
            return 0;
        }
    }

    // ---------------------------------------------------------
    // Classe permettant la gestion de l’envoi UART
    // ---------------------------------------------------------
    public class SendSignal : Signal
    {
        // Etat de sauvegarde du signal
        private bool m_sauvegarde;

        // Tableau contenant la trame à envoyer
        private char[] m_tb_trameSend;

        // ---------------------------------------------------------
        // Port série utilisé pour l’envoi UART
        // ---------------------------------------------------------
        public SerialPort PortSerie { get; set; }

        // ---------------------------------------------------------
        // Accès au mode sauvegarde
        // ---------------------------------------------------------
        public bool Sauvegarde
        {
            get => m_sauvegarde;
            set => m_sauvegarde = value;
        }

        // ---------------------------------------------------------
        // Accès à la trame d’envoi
        // ---------------------------------------------------------
        public char[] TrameSend
        {
            get => m_tb_trameSend;
            set => m_tb_trameSend = value;
        }

        // ---------------------------------------------------------
        // Index représentant la forme du signal sélectionnée
        // ---------------------------------------------------------
        public int FormeIndex { get; set; }

        // ---------------------------------------------------------
        // Tableau contenant les caractères associés aux formes
        //
        // C = carré
        // D = dent de scie
        // S = sinus
        // T = triangle
        // ---------------------------------------------------------
        private char[] formes = { 'C', 'D', 'S', 'T' };

        // ---------------------------------------------------------
        // Construit la trame UART à envoyer
        //
        // Exemple :
        // !S=CF=1000A=500O=+20W=1#
        // ---------------------------------------------------------
        public string CoderTrame()
        {
            // Variable contenant l’offset converti en texte
            string offsetString;

            // Si offset positif ajoute le signe "+"
            if (Offset >= 0)
            {
                offsetString = "+" + Offset.ToString("D2");
            }
            else
            {
                // Sinon garde directement la valeur négative
                offsetString = Offset.ToString("D2");
            }

            // Construction complète de la trame
            string trame = string.Format("!S={0}F={1}A={2}O={3}W={4}#",
                                         formes[FormeIndex],
                                         Frequence,
                                         Amplitude,
                                         offsetString,
                                         Sauvegarde ? 1 : 0);

            // Conversion de la trame en tableau de caractères
            m_tb_trameSend = trame.ToCharArray();

            // Retourne la trame finale
            return trame;
        }

        // ---------------------------------------------------------
        // Envoie la trame via le port série
        //
        // Retour :
        //  1  = succès
        //  0  = port fermé ou null
        // -1  = erreur d’envoi
        // ---------------------------------------------------------
        public override int EnvoyerSignal()
        {
            // Vérifie que le port série existe et est ouvert
            if (PortSerie != null && PortSerie.IsOpen)
            {
                try
                {
                    // Génère la trame UART
                    string trame = CoderTrame();

                    // Envoie la trame sur le port série
                    PortSerie.Write(trame);

                    // Retour succès
                    return 1;
                }
                catch
                {
                    // Retour erreur d’envoi
                    return -1;
                }
            }

            // Retour si port fermé ou inexistant
            return 0;
        }
    }

    // ---------------------------------------------------------
    // Classe permettant la gestion de la réception UART
    // ---------------------------------------------------------
    public class ReceiveSignal : Signal
    {
        // Tableau contenant la trame reçue
        private int[] m_tb_trameReceived;

        // ---------------------------------------------------------
        // Accès à la trame reçue
        // ---------------------------------------------------------
        public int[] TrameReceived
        {
            get => m_tb_trameReceived;
            set => m_tb_trameReceived = value;
        }

        // ---------------------------------------------------------
        // Fonction de réception
        // ---------------------------------------------------------
        public override int ReceptionSignal()
        {
            return 1;
        }

        // ---------------------------------------------------------
        // Fonction de décodage d’une trame reçue
        // ---------------------------------------------------------
        public virtual int DecoderTrame(string trame)
        {
            return 1;
        }
    }
}
