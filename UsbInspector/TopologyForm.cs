using System;
using System.Windows.Forms;
using UsbInspector.Services;

namespace UsbInspector
{
    public partial class TopologyForm : Form
    {
        private readonly UsbQueryService _svc = new UsbQueryService();
        public TopologyForm()
        {
            InitializeComponent();
        }

        private void TopologyForm_Load(object sender, EventArgs e)
        {
            LoadTree();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTree();
        }

        private void LoadTree()
        {
            tree.BeginUpdate();
            tree.Nodes.Clear();
            try
            {
                var nodes = _svc.BuildUsbNetworkTopology();
                foreach (var n in nodes)
                    tree.Nodes.Add(ToTreeNode(n));
                tree.ExpandAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "加载拓扑失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                tree.EndUpdate();
            }
        }

        private TreeNode ToTreeNode(TopologyNode n)
        {
            var t = new TreeNode(n.Text);
            foreach (var c in n.Children)
                t.Nodes.Add(ToTreeNode(c));
            return t;
        }
    }
}