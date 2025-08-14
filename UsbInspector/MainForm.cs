using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using UsbInspector.Models;
using UsbInspector.Services;
using UsbInspector.Utils;

namespace UsbInspector
{
    public partial class MainForm : Form
    {
        private readonly UsbQueryService _service = new UsbQueryService();
        private List<UsbNetworkAdapterInfo> _netRows = new List<UsbNetworkAdapterInfo>();
        private List<UsbDeviceInfo> _usbRows = new List<UsbDeviceInfo>();
        private bool _onlyConnected = false;
        private bool _onlyHasIp = false;

        public MainForm()
        {
            InitializeComponent();
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await RefreshAllAsync();
        }

        private async Task RefreshAllAsync()
        {
            UseWaitCursor = true;
            toolStatus.Text = "扫描中…";
            try
            {
                await RefreshNetAsync();
                await RefreshUsbAsync();
                toolStatus.Text = $"扫描完成：网络适配器 {_netRows.Count}，非网络设备 {_usbRows.Count}";
            }
            catch (Exception ex)
            {
                Logger.Error("扫描失败", ex);
                MessageBox.Show(this, ex.Message, "扫描失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                toolStatus.Text = "扫描失败";
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private async Task RefreshNetAsync()
        {
            _netRows = await _service.GetUsbNetworkAdaptersAsync(_onlyConnected, _onlyHasIp);
            gridNet.AutoGenerateColumns = true;
            gridNet.DataSource = _netRows;
        }

        private async Task RefreshUsbAsync()
        {
            _usbRows = await _service.GetUsbNonNetworkUsbDevicesAsync();
            gridUsb.AutoGenerateColumns = true;
            gridUsb.DataSource = _usbRows;
        }

        private async void btnRefreshNet_Click(object sender, EventArgs e) => await RefreshNetAsync();
        private async void btnRefreshUsb_Click(object sender, EventArgs e) => await RefreshUsbAsync();

        private void btnExportNet_Click(object sender, EventArgs e)
        {
            if (_netRows == null || _netRows.Count == 0) return;
            using (var sfd = new SaveFileDialog { Filter = "CSV 文件|*.csv", FileName = "usb_network_adapters.csv" })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    CsvExport(sfd.FileName, _netRows.Select(r => new Dictionary<string, string>
                    {
                        ["Name"] = r.Name,
                        ["Description"] = r.Description,
                        ["TypeHint"] = r.TypeHint,
                        ["PNPDeviceID"] = r.PNPDeviceID,
                        ["Guid"] = r.Guid,
                        ["MAC"] = r.MACAddress,
                        ["DHCPEnabled"] = r.DHCPEnabled?.ToString() ?? "",
                        ["IPv4"] = string.Join(";", r.IPv4Addresses ?? new List<string>()),
                        ["IPv6"] = string.Join(";", r.IPv6Addresses ?? new List<string>()),
                        ["ConnectionStatus"] = r.ConnectionStatus ?? "",
                    }));
                }
            }
        }

        private void btnExportUsb_Click(object sender, EventArgs e)
        {
            if (_usbRows == null || _usbRows.Count == 0) return;
            using (var sfd = new SaveFileDialog { Filter = "CSV 文件|*.csv", FileName = "usb_non_network_devices.csv" })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    CsvExport(sfd.FileName, _usbRows.Select(r => new Dictionary<string, string>
                    {
                        ["Name"] = r.Name,
                        ["Status"] = r.Status,
                        ["PNPClass"] = r.PNPClass,
                        ["ClassGuid"] = r.ClassGuid,
                        ["Manufacturer"] = r.Manufacturer,
                        ["PNPDeviceID"] = r.PNPDeviceID,
                        ["DeviceID"] = r.DeviceID,
                    }));
                }
            }
        }

        private void CsvExport(string file, IEnumerable<Dictionary<string, string>> rows)
        {
            var list = rows.ToList();
            if (!list.Any()) return;
            var headers = list.First().Keys.ToList();
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", headers.Select(h => "\"" + h.Replace("\"","\"\"") + "\"")));
            foreach (var row in list)
            {
                sb.AppendLine(string.Join(",", headers.Select(h => "\"" + (row.ContainsKey(h) ? (row[h] ?? "").Replace("\"","\"\"") : "") + "\"")));
            }
            File.WriteAllText(file, sb.ToString(), Encoding.UTF8);
            toolStatus.Text = $"已导出：{file}";
        }

        private void btnOpenDevMgr_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("devmgmt.msc");
            }
            catch (Exception ex)
            {
                Logger.Error("打开设备管理器失败", ex);
                MessageBox.Show(this, ex.Message, "无法打开设备管理器", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDiagnose_Click(object sender, EventArgs e)
        {
            if (gridNet.CurrentRow?.DataBoundItem is not UsbNetworkAdapterInfo row) return;
            try
            {
                UseWaitCursor = true;
                var text = await Task.Run(() => IpHelpers.RunIpConfigAll());
                var viewer = new TextViewerForm();
                viewer.TextContent = text;
                viewer.TitleText = "ipconfig /all 输出（只读）";
                viewer.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Logger.Error("诊断失败", ex);
                MessageBox.Show(this, ex.Message, "诊断失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void btnCopyIp_Click(object sender, EventArgs e)
        {
            if (gridNet.CurrentRow?.DataBoundItem is not UsbNetworkAdapterInfo row) return;
            var ip = IpHelpers.ChooseBestIp(row);
            if (string.IsNullOrEmpty(ip))
            {
                MessageBox.Show(this, "未找到可复制的 IP。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Clipboard.SetText(ip);
            toolStatus.Text = $"已复制 IP：{ip}";
        }

        private void btnTopology_Click(object sender, EventArgs e)
        {
            using (var f = new TopologyForm())
                f.ShowDialog(this);
        }

        private void btnExportNetJson_Click(object sender, EventArgs e)
        {
            if (_netRows == null || _netRows.Count == 0) return;
            using (var sfd = new SaveFileDialog { Filter = "JSON 文件|*.json", FileName = "usb_network_adapters.json" })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    var json = new JavaScriptSerializer().Serialize(_netRows);
                    File.WriteAllText(sfd.FileName, json, Encoding.UTF8);
                    toolStatus.Text = $"已导出：{sfd.FileName}";
                }
            }
        }

        private void btnCopyRowJson_Click(object sender, EventArgs e)
        {
            if (gridNet.CurrentRow?.DataBoundItem is not UsbNetworkAdapterInfo row) return;
            var json = new JavaScriptSerializer().Serialize(row);
            Clipboard.SetText(json);
            toolStatus.Text = "已复制当前行(JSON)";
        }

        private void btnExportUsbJson_Click(object sender, EventArgs e)
        {
            if (_usbRows == null || _usbRows.Count == 0) return;
            using (var sfd = new SaveFileDialog { Filter = "JSON 文件|*.json", FileName = "usb_non_network_devices.json" })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    var json = new JavaScriptSerializer().Serialize(_usbRows);
                    File.WriteAllText(sfd.FileName, json, Encoding.UTF8);
                    toolStatus.Text = $"已导出：{sfd.FileName}";
                }
            }
        }

        private void btnCopyUsbRowJson_Click(object sender, EventArgs e)
        {
            if (gridUsb.CurrentRow?.DataBoundItem is not UsbDeviceInfo row) return;
            var json = new JavaScriptSerializer().Serialize(row);
            Clipboard.SetText(json);
            toolStatus.Text = "已复制当前行(JSON)";
        }

        private async void chkFilter_CheckedChanged(object sender, EventArgs e)
        {
            _onlyConnected = chkConnected.Checked;
            _onlyHasIp = chkHasIp.Checked;
            await RefreshNetAsync();
        }
    }
}