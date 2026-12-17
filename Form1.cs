namespace WinFormsApp2
{
    public partial class btnCaIc : Form
    {
        public btnCaIc()
        {
            InitializeComponent();
        }
        private void btnCalc_Click(object sender, EventArgs e)
        {
            int price = int.Parse(txtPrice.Text);
            int paid = int.Parse(txtPaid.Text);
            bool isPriceOk = int.TryParse(txtPrice.Text, out price);
            bool isPaidOk = int.TryParse(txtPaid.Text, out paid);
            lstDetail.Items.Clear();

            if (!isPriceOk || !isPaidOk)
            {
                lblChange.Text = "請輸入數字";
                return;
            }

            int change = paid - price;
            lstDetail.Items.Clear();
            if (change >= 0)
            {
                lblChange.Text = "應找：" + change + " 元";
                int[] units = { 1000, 500, 100, 50, 10, 5, 1 };
                int remain = change;
                for (int i = 0; i < units.Length; i++)
                {
                    int count = remain / units[i];
                    remain = remain % units[i];
                    if (count > 0)
                    {
                        lstDetail.Items.Add(units[i] + " 元 × " + count);
                    }
                }
            }
            else
            {
                lblChange.Text = "金額不足";
            }
        }
        private void lblChange_Click(object sender, EventArgs e)
        {

        }
    }
}
