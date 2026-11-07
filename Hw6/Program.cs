using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hw6
{
    public enum AccType
    {
        saving,
        current
    }
    public class BankAccount
    {
        private static int s_numberseed = 0;
        private string Number 
        {
            get;
            set;
        }
       // public string Name { get; set;  }
        private decimal Balance { get; set;  }
        private AccType accType {  get; set; }
        public string number
        {
            get { return Number; }
            set {  Number = value; }
        }
        public decimal balance
        {
            get { return Balance; }
            set {  Balance = value; }
        }
        public AccType Type 
        { 
            get { return accType; }
            set {  accType = value; }
        }
        public BankAccount(string number, decimal balance, AccType accType)
        {
            Number = number;
            number = s_numberseed.ToString();
            s_numberseed++;
            Balance = balance;
            this.accType = accType;
        }
        public BankAccount()
        {
            Number = "";
            Balance = 0;
            accType = AccType.current;
        }
        public void Print()
        {
            string nameType = "";
            if (accType == AccType.current)
            {
                nameType = "текущий";
            }
            else
            {
                nameType = "сберегательный";
            }
            Console.WriteLine($"Номер счета :{number} \nБаланс :{balance} \nТип счета {Type}");
        }
    }
    internal class Program
    {
        
        
       
        static void Main(string[] args)
        {
            BankAccount bankAccountTest = new BankAccount();
            bankAccountTest.number = "001";
            bankAccountTest.balance = 0;
            bankAccountTest.Type = AccType.saving;
            bankAccountTest.Print();
        }
    }
}
