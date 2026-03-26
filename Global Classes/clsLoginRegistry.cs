using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Global_Classes
{
    public class clsLoginRegistry
    {
        static string  keyPath = @"HKEY_CURRENT_USER\SOFTWARE\BMS";
        static string valueName1 = "Username";
        static string valueName2 = "Password";

        public static bool RememberUserNameAndPasswordInRegistry(string userName, string password)
        {
            string valueData1 = userName;
            string valueData2 = password;   
            
            try
            {

                Registry.SetValue(keyPath, valueName1, valueData1, RegistryValueKind.String);
                Registry.SetValue(keyPath, valueName2, valueData2, RegistryValueKind.String);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        public static bool GetSortedCredentialFromRegistry(ref string userName, ref string password)
        {
            
            
            try
            {

                userName = Registry.GetValue(keyPath, valueName1, null) as string;
                password = Registry.GetValue(keyPath, valueName2, null) as string;

                if (userName != null && password != null)
                    return true;

                return false;
            
            }
            catch (Exception ex)
            {
                Console.WriteLine($"an error occared {ex.Message}");
            }
            return false;
        }
    }
}
