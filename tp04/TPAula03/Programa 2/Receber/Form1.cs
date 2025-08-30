using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Receber
{
    public partial class Form1 : Form
    {
        //SOCKET ENVIAR E AFINS
        Socket socketenviar = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.IP);
        IPEndPoint enderecoEnviar = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9070);


        //SOCKET RECEBER E AFINS
        Socket socketreceber = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.IP);
        EndPoint enderecoReceber = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9060);
        byte[] data = new byte[1024];
        int qtdbytes;
        Thread mythread;

        public Form1()
        {
            InitializeComponent();

            //Receber
            socketreceber.Bind(enderecoReceber);

        }
        private void meuProcesso()
        {
            while (true)
            {
                qtdbytes = socketreceber.ReceiveFrom(data, ref enderecoReceber);
                lb_Chat.Invoke((Action)delegate ()
                {
                    lb_Chat.Items.Add(Encoding.ASCII.GetString(data, 0, qtdbytes));
                });
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button aux = (Button)sender;

            if (aux.Text == "Ativar Recebimento")
            {
                aux.Text = "Desativar Recebimento";
                mythread = new Thread(new ThreadStart(this.meuProcesso));
                mythread.Start();
            }
            else
            {
                aux.Text = "Ativar Recebimento";
                mythread.Abort();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            socketenviar.Close();
            socketreceber.Close();

        }

  

        private void bt_Enviar_Click(object sender, EventArgs e)
        {
            lb_Chat.Items.Add("Tiago escreveu: " + tb_Mensagem.Text);
            socketenviar.SendTo(Encoding.ASCII.GetBytes("Tiago escreveu: " + tb_Mensagem.Text), enderecoEnviar);
        }
    }
}
