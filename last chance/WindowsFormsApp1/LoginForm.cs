using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class LoginForm : Form
    {
        private RepairService _service = new RepairService();
        private List<string> _categories = new List<string> { "Запчасти", "Автомобиль", "Клиент", "Проблема" };

        public LoginForm()
        {
            InitializeComponent();

            cmbCategory.DataSource = new BindingSource(_categories, null);
            cmbFilterCategory.DataSource = new BindingSource(_categories, null);
            RefreshGrid();
            UpdateBalance();
        }
        private void btnAddTransaction_Click(object sender, EventArgs e)
        {
            var amount = chkIsIncome.Checked ? Math.Abs(numAmount.Value) : -Math.Abs(numAmount.Value);
            _service.AddTransaction(new Transaction
            {
                Дата = dtpDate.Value,
                Описание = txtDescription.Text,
                Сумма = (decimal)amount,
                Категории = cmbCategory.Text
            });
            RefreshGrid();
            UpdateBalance();
        }

        private void btnFilterByCategory_Click(object sender, EventArgs e)
        {
            var filtered = _service.GetTransactionsByCategory(cmbFilterCategory.Text);
            dgvTransactions.DataSource = filtered;
        }

        private void btnSetBudget_Click(object sender, EventArgs e)
        {
            _service.SetBudgetPlan(cmbCategory.Text, (decimal)numBudgetAmount.Value);
            RefreshBudgetGrid();
        }

        private void RefreshGrid()
        {
            dgvTransactions.DataSource = _service.GetAllTransactions();
        }

        private void RefreshBudgetGrid()
        {
            var budgetStatus = _service.GetBudgetPlans().Select(b => new
            {
                Категория = b.Category,
                План = b.PlannedAmount,
                Факт = _service.GetActualSpending(b.Category),
                Перерасход = _service.GetActualSpending(b.Category) > b.PlannedAmount
            }).ToList();
            dgvBudgetStatus.DataSource = budgetStatus;
        }

        private void UpdateBalance()
        {
            lblBalance.Text = $"Сумма: {_service.GetTotalBalance():C}";
        }
    }
}
