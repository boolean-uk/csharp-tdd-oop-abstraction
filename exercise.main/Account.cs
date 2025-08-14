using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise.main
{
    public class Account
    {
        private string _email;
        private string _password;

        public Account(string email, string password)
        {
            Email = email;
            Password = password;
            Disabled = true; // accounts are disabled by default
        }

        public bool CanLogin(string email, string password, out string message)
        {
            if (Disabled)
            {
                message = "Account is disabled. Please contact support.";
                return false;
            }
            if (_email != email || _password != password)
            {
                message = "Invalid email or password.";
                return false;
            }
            message = "Login successful.";
            return true;
        }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
                {
                    throw new ArgumentException("Invalid email address.");
                }
                _email = value;
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 8)
                {
                    throw new ArgumentException("invalid password");
                }
                _password = value;
            }
        }

        public bool Disabled { get; set; }
    }
}
