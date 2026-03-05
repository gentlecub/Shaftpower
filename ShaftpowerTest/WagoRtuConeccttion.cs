using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modbus.Device;

namespace ShaftpowerTest
{
    public class WagoRtuConnection : IDisposable
    {
        private SerialPort _serialPort;
        private ModbusSerialMaster _master;
        private byte _slaveAddress;
        private bool _isConnected;

        public WagoRtuConnection(string portName, int baudRate, byte slaveAddress)
        {
            _slaveAddress = slaveAddress;
            _serialPort = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One);
            _serialPort.ReadTimeout = 1000;
            _serialPort.WriteTimeout = 1000;
            _isConnected = false;
        }

        // Método para conectar
        public bool Connect()
        {
            try
            {
                if (!_serialPort.IsOpen)
                {
                    _serialPort.Open();
                    _master = ModbusSerialMaster.CreateRtu(_serialPort);
                    _isConnected = true;
                    Console.WriteLine("Connected to the Modbus RTU device.");
                }
                return _isConnected;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to the device: {ex.Message}");
                return false;
            }
        }

        // Método para verificar si está conectado
        public bool IsConnected()
        {
            return _isConnected && _serialPort.IsOpen;
        }

        // Método para leer bobinas (coils) desde el dispositivo esclavo
        public bool[] ReadCoils(ushort startAddress, ushort numCoils)
        {
            if (IsConnected())
            {
                try
                {
                    bool[] coils = _master.ReadCoils(_slaveAddress, startAddress, numCoils);
                    return coils;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error reading coils: {ex.Message}");
                    return null;
                }
            }
            else
            {
                Console.WriteLine("Not connected to the device.");
                return null;
            }
        }

        // Método para desconectar
        public void Disconnect()
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
                _isConnected = false;
                Console.WriteLine("Disconnected from the Modbus RTU device.");
            }
        }

        // Implementación del patrón Dispose para liberar recursos
        public void Dispose()
        {
            if (_serialPort != null)
            {
                if (_serialPort.IsOpen)
                {
                    _serialPort.Close();
                }
                _serialPort.Dispose();
            }
            if (_master != null)
            {
                _master.Dispose();
            }
            Console.WriteLine("Resources have been released.");
        }
    }
}
