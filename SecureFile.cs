using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public class SecureFile
{
    private static readonly byte[] Key = Encoding.UTF8.GetBytes("votre_cle_secrete_32_caracteres!"); // 32 bytes = 256 bits
    private static readonly byte[] IV = Encoding.UTF8.GetBytes("votre_iv_16_cara"); // 16 bytes = 128 bits

    public static void EncryptPatientData(string nom, string prenom, string password, string filePath)
    {
        string data = $"{nom}|{prenom}|{password}";

        using (Aes aes = Aes.Create())
        {
            aes.Key = Key;
            aes.IV = IV;

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            using (CryptoStream cs = new CryptoStream(fs, encryptor, CryptoStreamMode.Write))
            using (StreamWriter sw = new StreamWriter(cs))
            {
                sw.Write(data);
            }
        }
    }

    public static string[] DecryptPatientData(string filePath)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Key;
            aes.IV = IV;

            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            using (CryptoStream cs = new CryptoStream(fs, decryptor, CryptoStreamMode.Read))
            using (StreamReader sr = new StreamReader(cs))
            {
                string decrypted = sr.ReadToEnd();
                return decrypted.Split('|');
            }
        }
    }
}
