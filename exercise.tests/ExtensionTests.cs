using System;
using NUnit.Framework;
using exercise.main;

namespace exercise.tests
{
    [TestFixture]
    public class ExtensionTests
    {
        [Test]
        public void Account_Creation_SetsEmailAndPassword()
        {
            var account = new Account("user@example.com", "password123");
            Assert.AreEqual("user@example.com", account.Email);
            Assert.AreEqual("password123", account.Password);
        }

        [Test]
        public void Account_PasswordTooShort_ThrowsException()
        {
            var ex = Assert.Throws<ArgumentException>(() => new Account("user@example.com", "short"));
            Assert.That(ex.Message.ToLower(), Does.Contain("invalid password"));
        }

        [Test]
        public void Account_EmailWithoutAtSymbol_ThrowsException()
        {
            var ex = Assert.Throws<ArgumentException>(() => new Account("userexample.com", "password123"));
            Assert.That(ex.Message.ToLower(), Does.Contain("invalid email"));
        }

        [Test]
        public void Account_DisabledByDefault()
        {
            var account = new Account("user@example.com", "password123");
            Assert.IsTrue(account.Disabled);
        }

        [Test]
        public void Account_CanLogin_ReturnsDisabledMessageIfDisabled()
        {
            var account = new Account("user@example.com", "password123");
            string message;
            bool canLogin = account.CanLogin("user@example.com", "password123", out message);
            Assert.IsFalse(canLogin);
            Assert.That(message.ToLower(), Does.Contain("disabled"));
        }

        [Test]
        public void Account_CanLogin_ReturnsSuccessIfEnabled()
        {
            var account = new Account("user@example.com", "password123");
            account.Disabled = false;
            string message;
            bool canLogin = account.CanLogin("user@example.com", "password123", out message);
            Assert.IsTrue(canLogin);
            Assert.That(message.ToLower(), Does.Contain("successful"));
        }
    }
}
