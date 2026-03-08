using TreeNode.Library;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TreeNode.Winfom
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLeggi_Click(object sender, EventArgs e)
        {
            TreeNode<string> root = BuildTree(txtFilePath.Text);
            
            LoadTreeView(root);
        }

        void LoadTreeView(TreeNode<string> root)
        {
            treeView.Nodes.Clear();

            var winNode = ConvertToWinNode(root);
            treeView.Nodes.Add(winNode);

            treeView.ExpandAll();
        }

        System.Windows.Forms.TreeNode ConvertToWinNode(TreeNode<string> node)
        {
            var winNode = new System.Windows.Forms.TreeNode(node.Value);

            foreach (var child in node.Nodes)
            {
                winNode.Nodes.Add(ConvertToWinNode(child));
            }

            return winNode;
        }

        static TreeNode<string> BuildTree(string path)
        {
            var lastNodeAtLevel = new Dictionary<int, TreeNode<string>>();
            TreeNode<string> root = null;

            foreach (var line in File.ReadLines(path))
            {
                int level = 0;

                while (level < line.Length && line[level] == '-')
                    level++;

                string value = line.Substring(level);

                var node = new TreeNode<string> { Value = value };

                if (level == 0)
                {
                    root = node;
                }
                else
                {
                    var parent = lastNodeAtLevel[level - 1];
                    parent.Nodes.Add(node);
                }

                lastNodeAtLevel[level] = node;
            }

            return root;
        }
    }
}
