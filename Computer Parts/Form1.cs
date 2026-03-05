using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Computer_Parts
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ComputerPartsImg.Image = Computer_Parts.Properties.Resources.Cpu;
            Description.Text = "The Central Processing Unit (CPU) is the primary component of a computer that performs most of the processing inside a computer. It is often referred to as the 'brain' of the computer because it executes instructions from programs and manages the flow of data within the system. The CPU consists of multiple cores that can handle different tasks simultaneously, allowing for efficient multitasking and improved performance.";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ComputerPartsImg.Image = Computer_Parts.Properties.Resources.RAM;
            Description.Text = "Random Access Memory (RAM) is a type of computer memory that is used to temporarily store data and instructions that the CPU needs while performing tasks. RAM allows for fast read and write access, which helps improve the overall performance of a computer. When a program is running, it loads data into RAM so that the CPU can quickly access it, making it an essential component for multitasking and running applications efficiently.";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ComputerPartsImg.Image = Computer_Parts.Properties.Resources.INPUT;
            Description.Text = "Input devices are hardware components that allow users to interact with a computer by providing data and commands. Common input devices include keyboards, mice, touchscreens, scanners, and microphones. These devices enable users to enter text, navigate the user interface, capture images or audio, and perform various other functions that facilitate communication between the user and the computer.";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void SSDButton_Click(object sender, EventArgs e)
        {
            ComputerPartsImg.Image = Computer_Parts.Properties.Resources.SSD;
            Description.Text = "A solid-state drive (SSD) is a type of non-volatile storage media that stores persistent data on solid-state flash memory. It is used in computers and other devices to store data and applications, and it is known for its fast read and write speeds compared to traditional hard disk drives (HDDs). SSDs have no moving parts, which makes them more durable and less prone to mechanical failure than HDDs.";
        }

        private void PSUButton_Click(object sender, EventArgs e)
        {
            ComputerPartsImg.Image = Computer_Parts.Properties.Resources.PSU;
            Description.Text = "A power supply unit (PSU) is an essential component of a computer that converts electrical power from an outlet into usable power for the internal components of the computer. It takes the alternating current (AC) from the wall outlet and converts it into direct current (DC) that the computer's components can use. The PSU also regulates the voltage to ensure that the components receive a consistent and stable power supply, which is crucial for the proper functioning of the computer.";
        }

        private void OPButton_Click(object sender, EventArgs e)
        {
            ComputerPartsImg.Image = Computer_Parts.Properties.Resources.OUTPUT;
            Description.Text = "Output devices are hardware components that receive data from a computer and present it to the user in a human-readable form. Common output devices include monitors, printers, speakers, and headphones. These devices allow users to see, hear, or otherwise perceive the results of their interactions with the computer, such as displaying text and images on a screen or producing sound through speakers.";
        }
    }
}
