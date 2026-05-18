using System;
using System.IO.Ports;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCsTp2Pwm
{
    public class Signal
    {
        protected ushort m_amplitude;
        protected ushort m_frequence;
        protected short m_offset;
        protected string[] m_tb_signal;

        public string[] TbSignal
        {
            get => m_tb_signal;
            set => m_tb_signal = value;
        }
        public ushort Amplitude
        {
            get => m_amplitude;
            set => m_amplitude = value;
        }

        public ushort Frequence
        {
            get => m_frequence;
            set => m_frequence = value;
        }

        public short Offset
        {
            get => m_offset;
            set => m_offset = value;
        }


        public virtual int EnvoyerSignal() { return 0; }
        public virtual int ReceptionSignal() { return 0; }
    }

    // Classe pour gérer l’envoi d’un signal via une trame UART
    public class SendSignal : Signal
    {
        private bool m_sauvegarde;               
        private char[] m_tb_trameSend;           

        public SerialPort PortSerie { get; set; } // port com utiliser pour l’envoi des trames

        public bool Sauvegarde
        {
            get => m_sauvegarde;
            set => m_sauvegarde = value;
        }

        public char[] TrameSend
        {
            get => m_tb_trameSend;
            set => m_tb_trameSend = value;
        }

        public int FormeIndex { get; set; } // l'index qui defini la forme selectionner

        private char[] formes = { 'C', 'D', 'S', 'T' }; // caractere definissant la forme du signal
                                                        // C = carré
                                                        // D = dent de scie 
                                                        // S = sinus 
                                                        // T = triangle

        // Construit une trame a envoyer à partir des signaux
        public string CoderTrame()
        {
            string offsetString;

            if (Offset >= 0)
            {
                offsetString = "+" + Offset.ToString("D2");
            }
            else
            {
                offsetString = Offset.ToString("D2");
            }

            string trame = string.Format("!S={0}F={1}A={2}O={3}W={4}#",
                                         formes[FormeIndex],
                                         Frequence,
                                         Amplitude,
                                         offsetString,
                                         Sauvegarde ? 1 : 0);

            m_tb_trameSend = trame.ToCharArray(); 
            return trame;
        }

        // Envoie la trame générée via le port série
        public override int EnvoyerSignal()
        {
            if (PortSerie != null && PortSerie.IsOpen)
            {
                try
                {
                    string trame = CoderTrame();
                    PortSerie.Write(trame);
                    return 1; // succès
                }
                catch
                {
                    return -1; // erreur d'envoi
                }
            }
            return 0; // port non ouvert ou null
        }
    }

    // Classe qui gére la réception d’un signal
    public class ReceiveSignal : Signal
    {
        private int[] m_tb_trameReceived; 

        public int[] TrameReceived
        {
            get => m_tb_trameReceived;
            set => m_tb_trameReceived = value;
        }

        public override int ReceptionSignal()
        {
            return 1;
        }

        public virtual int DecoderTrame(string trame)
        {
            return 1;
        }
    }
}
