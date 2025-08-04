using System;
using System.Threading.Tasks;

namespace TCMSmartPharmacy.Services
{
    public class ModbusService
    {
        private bool _isConnected;

        public bool IsConnected => _isConnected;

        public void Connect(string ipAddress, int port)
        {
            try
            {
                // 实际的Modbus连接逻辑
                _isConnected = true;
            }
            catch (Exception ex)
            {
                throw new Exception($"连接设备失败: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            _isConnected = false;
        }

        public async Task<int[]> ReadHoldingRegistersAsync(int startAddress, int count)
        {
            if (!_isConnected)
                throw new InvalidOperationException("设备未连接");

            // 模拟读取数据
            await Task.Delay(100);
            return new int[count];
        }

        public async Task WriteHoldingRegistersAsync(int startAddress, int[] values)
        {
            if (!_isConnected)
                throw new InvalidOperationException("设备未连接");

            // 模拟写入数据
            await Task.Delay(100);
        }
    }
}
