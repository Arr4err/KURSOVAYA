using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class Transaction
    {
        public int Id { get; set; }
        public DateTime Дата { get; set; }
        public string Описание { get; set; }
        public decimal Сумма { get; set; }
        public string Категории { get; set; }
        public bool Доход => Сумма >= 0;
    }
}
