using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank
{
    internal class UserDatabase
    {
        private List<User> users = [];

        public bool Signup(string name, string phone, string password, string city)
        {
            // TODO: Return false if validation failed

            User user = new();
            user.Name = name;
            user.PhoneNumber = phone;
            user.Password = password;
            user.City = city;

            users.Add(user);
            return true;
        }

        public User Login(string phone, string password)
        {
            foreach (User user in users)
            {
                if (user.PhoneNumber == phone && user.Password == password)
                {
                    return user;
                }
            }

            return null;
        }
    }
}
