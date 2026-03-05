using EasyModbus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using NModbus;
using NModbus.Device;
using DevExpress.Entity.Model.Metadata;

namespace ShaftpowerTest
{
    public class MyModbusFactory:IDisposable
    {

        private string _ipAddress { get; set; }
        private int _port { get; set; }
        private ModbusFactory _client { get; set; }
        private TcpClient _tcpClient { get; set; }

        

        IModbusMaster _master {  get; set; }

        public TcpClient TcpClient
        {
            get { return this._tcpClient; }
        }
        public ModbusFactory Client
        {
            get { return this._client; }
        }
        public IModbusMaster Master
        {
            get { return this._master; }
        }

        public MyModbusFactory(string ipAddress, int port)
        {
            this._ipAddress = ipAddress;
            this._port = port;
            
        }

        public string Connect()
        {
            string message;
            try
            {

                _tcpClient = new TcpClient(_ipAddress, _port);
                _client = new ModbusFactory();
                _master = _client.CreateMaster(_tcpClient);

                // Crear una instancia de ModbusIpMaster

                if (_tcpClient.Connected)
                {
                    message = "Connection established with WAGO device.";
                }
                else
                {
                    message = "Failed to establish a connection.";
                }
            }
            catch (SocketException ex)
            {
                // Manejar excepciones relacionadas con el socket
                Console.WriteLine($"SocketException: {ex.Message}");
                message = $"Error al conectar con el dispositivo WAGO: {ex.Message}";
            }
            catch (Exception ex)
            {
                // Manejar cualquier otra excepción
                Console.WriteLine($"Exception: {ex.Message}");
                message = $"Error al conectar con el dispositivo WAGO: {ex.Message}";
            }
            return message;
        }

        public bool IsConnected()
        {
            try
            {

                return _tcpClient.Connected;
            }
            catch
            {
                return false;
            }

        }
        public void Disconnect()
        {
            if (_tcpClient != null && _tcpClient.Connected)
            {
                _tcpClient.Close();
                _tcpClient = null;
            }
        }
        public void Dispose()
        {
            Disconnect();
        }

        public ushort[] ReadRegisters(byte ModbusId, ushort startAddress, ushort numberOfPoints) 
        {
            try
            {   
                ushort[] outputData = _master.ReadHoldingRegisters(ModbusId, startAddress, numberOfPoints);
                ushort[] formattedData = new ushort[outputData.Length];
                for (int i = 0; i < outputData.Length; i++)
                {

                    formattedData[i] = outputData[i];
                }
                return formattedData;
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }
         public bool[] ReadCoils(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            try 
            {
                bool[] outputData = _master.ReadCoils(slaveAddress, startAddress, numberOfPoints);
                

                return outputData;
            }catch (Exception ex) 
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }

        public (ulong baja, ulong alta) LeerYDividirModbus(byte startAddress, ushort numberOfPoints, byte modbusId = 1)
        {
            try
            {
                ushort[] registers = _master.ReadHoldingRegisters(modbusId, startAddress, numberOfPoints);

                // Convertir los registros a un array de bytes
                byte[] data = new byte[registers.Length * 2];
                Buffer.BlockCopy(registers, 0, data, 0, registers.Length * 2);

                ulong baja = 0;
                ulong alta = 0;

                // Tomar del byte 0 al byte 7 para "baja"
                for (int i = 0; i < 8; i++)
                {
                    baja |= (ulong)data[i] << (i * 8);
                }

                // Tomar del byte 8 al byte 14 (7 bytes) para "alta"
                for (int i = 8; i < 15; i++)
                {
                    alta |= (ulong)data[i] << ((i - 8) * 8);
                }

                // Devolver los valores de baja y alta
                return (baja, alta);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer los registros Modbus: {ex.Message}");
                return (0, 0); // Devuelve 0 si hay un error
            }
        }


    }
}
