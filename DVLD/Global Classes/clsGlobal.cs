
using DVLD_Buisness;
using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace DVLD.Global_Classes
{
    static internal class clsGlobal
    {
        static public clsUser CurrentUser;

        private static readonly string KeyPath = @"HKEY_CURRENT_USER\Software\DVLD_System";

        static public bool RememberUsernameAndPassword(string Username, string Password)
        {
            try
            {
                // If both values are empty, delete saved credentials.
                if (Username == "" && Password == "")
                {
                    Registry.CurrentUser.DeleteSubKey(@"Software\DVLD_System", false);

                    return true;
                }

                Registry.SetValue(KeyPath, "Username", Username, RegistryValueKind.String);
                Registry.SetValue(KeyPath, "Password", Password, RegistryValueKind.String);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred: {ex.Message}");

                return false;
            }
        }

        // Read Username and Password from Windows Registry.
        static public bool GetStoredCredentail(
            ref string UserName, ref string Password)
        {
            try
            {
                string StoredUsername = Registry.GetValue(KeyPath, "Username", null) as string;
                string StoredPassword = Registry.GetValue(KeyPath, "Password", null) as string;

                if (StoredUsername != null && StoredPassword != null)
                {
                    UserName = StoredUsername;
                    Password = StoredPassword;

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred: {ex.Message}");

                return false;
            }
        }
    }
}
