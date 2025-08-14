using System.Windows.Forms;

namespace UsbInspector
{
    public partial class TextViewerForm : Form
    {
        public TextViewerForm()
        {
            InitializeComponent();
        }

        public string TitleText
        {
            get => this.Text;
            set => this.Text = value;
        }

        public string TextContent
        {
            get => txt.Text;
            set => txt.Text = value ?? "";
        }
    }
}