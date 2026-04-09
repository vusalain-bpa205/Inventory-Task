using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    internal class User
    {
       
            public string Username;
            public int Age;

            public User(string username, int age)
            {
                Username = username;
                Age = age;
            }

            public override string ToString()
            {
                return Username + " - " + Age;
            }
        }
    }

