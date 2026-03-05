using System;
using System.Net.Sockets;
using Modbus.Device;
using EasyModbus;
using DevExpress.XtraRichEdit.Import.OpenXml;

namespace ShaftpowerTest
{
    public class ConnectionModbus
    {
        private  int _port {  get; set; }
  
        private ModbusServer _master { get; set; }
      
        public ModbusServer Master
        { 
            get { return this._master; } 
        }

        public ConnectionModbus(int port ) 
        {
            this._port = port;
        }
        /*
        public string Connect()
        {
            string message;
            try
            {
                // Crear un cliente TCP para conectarse al dispositivo
                  _master = new ModbusServer();
                  _master.Port = this._port;
                  _

                
                // Crear una instancia de ModbusIpMaster

                if (_client.Connected)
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
        // Método para leer el estado de bobinas (outputs)

        public string TcpConnect()
        {
            string message;
            try
            {
                // Crear un cliente TCP para conectarse al dispositivo
                this._tcpClient = new TcpClient();
                // Intentar conectar al dispositivo en la IP y puerto especificados
                this._tcpClient.Connect(_ipAddress, _port);


                // Crear una instancia de ModbusIpMaster

                if (this._tcpClient.Connected)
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
        {   try
            {
                
                return _client.Connected;   
            }
            catch 
            {
                return false;
            }
           
        }
        public bool TcpIsConnected()
        {
            try
            {

                return this._tcpClient.Connected;
            }
            catch
            {
                return false;
            }

        }

        public bool[] ReadCoils(ushort startAddress, ushort numberOfPoints)
        {
            try
            {
                    return _client.ReadCoils(startAddress, numberOfPoints);
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer las bobinas: {ex.Message}");
                throw;
            }
        }

        public bool[] GetAllLedStatuses(ushort startAddress, ushort numberOfLeds)
        {
            try
            {
                

                // Lee el estado de las bobinas correspondientes a los LEDs
                bool[] coilStatuses = _client.ReadCoils(startAddress, numberOfLeds);

                // Verifica si el número de LEDs leídos coincide con el esperado
                if (coilStatuses.Length == numberOfLeds)
                {
                    return coilStatuses; // Array con el estado de los LEDs (true = encendido, false = apagado)
                }
                else
                {
                    throw new InvalidOperationException("El número de puntos leídos no coincide con el número de LEDs.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer los estados de los LEDs: {ex.Message}");
                throw;
            }
            
        }

        public void Disconnect()
        {
            if (_client != null && _client.Connected)
            {
                _client.Disconnect();
                _client = null;
            }
        }
        public void TcpDisconnect()
        {
            if (this._tcpClient != null && this._tcpClient.Connected)
            {
                this._tcpClient.Close();
                _client = null;
            }
        }

        public void Dispose()
        {
            Disconnect();
        }
        public void TcpDispose()
        {
            TcpDisconnect();
        }*/
    }

 

}




