using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;
using EasyModbus;
using System.Net.Sockets;
using System.IO;

namespace ShaftpowerTest
{
    public class RtuWagoConnection : IDisposable
    {
        private SerialPort serialPort;
        private ModbusClient modbusClient;
        private string portName;


        public ModbusClient ClientRtu
        {
            get { return this.modbusClient; }
        }
        public RtuWagoConnection(SerialPort serialPort)
        {
            this.serialPort = serialPort;
            this.portName = serialPort.PortName;
        }

        public string Connect()
        {
            string message;

            try
            {
                
                if (serialPort.IsOpen)
                {
                    serialPort.Close();
                }

                // Crear una instancia de ModbusClient con el puerto serial
                modbusClient = new ModbusClient(portName);
                modbusClient.Baudrate = 9600;
                modbusClient.Parity = System.IO.Ports.Parity.None;
                modbusClient.StopBits = System.IO.Ports.StopBits.One;
                //modbusClient.UnitIdentifier = 0x63;
                modbusClient.ConnectionTimeout = 3000;
                //modbusClient.ConnectionTimeout = 3000;
                modbusClient.Connect();

                if (modbusClient.Connected)
                {
                    message = $"Connection established with WAGO device. {portName}";
                }
                else
                {
                    message = "Failed to establish a connection.";
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                message = $"Error: Port access denied. {ex.Message}";
            }
            catch (IOException ex)
            {
                message = $"Error: I/O error with the port. {ex.Message}";
            }
            catch (Exception ex)
            {
                message = $"Error while connecting to the WAGO device: {ex.Message}";
            }

            return message;
        }

        public bool IsConnected()
        {
            return modbusClient != null && modbusClient.Connected;
        }

        public void Disconnect()
        {
            if (modbusClient != null && modbusClient.Connected)
            {
                modbusClient.Disconnect();
            }

            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
            }
        }

        public void Dispose()
        {
            Disconnect();
            if (serialPort != null)
            {
                serialPort.Dispose();
            }
        }
    }
}
