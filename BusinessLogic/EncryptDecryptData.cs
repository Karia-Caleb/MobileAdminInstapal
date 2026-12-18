using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Web;
using System.Runtime.InteropServices;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.VisualBasic;
using System.Diagnostics;
//using Microsoft.Reporting;
//using Microsoft.Reporting.WinForms;
using MySecurity;
 
    public  class EncryptDecryptData
    {
        private static BusinessLogic.Model.DataConnections blogic = new BusinessLogic.Model.DataConnections();
        static MySecurity.CryptoFactory cryptographyfactory = new MySecurity.CryptoFactory(); 

        private TripleDESCryptoServiceProvider TripleDes = new TripleDESCryptoServiceProvider();
        private byte[] TruncateHash(string key, int length)
        {

            SHA1CryptoServiceProvider sha1 = new SHA1CryptoServiceProvider();

            // Hash the key.
            byte[] keyBytes = System.Text.Encoding.Unicode.GetBytes(key);
            byte[] hash = sha1.ComputeHash(keyBytes);

            // Truncate or pad the hash.
            Array.Resize(ref hash, length);
            return hash;
        }
        public EncryptDecryptData(string key)
        {
            // Initialize the crypto provider.
            TripleDes.Key = TruncateHash(key, TripleDes.KeySize / 8);
            TripleDes.IV = TruncateHash("", TripleDes.BlockSize / 8);
        }

        public  string EncryptData(string Plaintext)
        {
            try
            {
                // Convert the plaintext string to a byte array.
                byte[] plaintextBytes = System.Text.Encoding.Unicode.GetBytes(Plaintext);

                // Create the stream.
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                // Create the encoder to write to the stream.
                CryptoStream encStream = new CryptoStream(ms, TripleDes.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write);

                // Use the crypto stream to write the byte array to the stream.
                encStream.Write(plaintextBytes, 0, plaintextBytes.Length);
                encStream.FlushFinalBlock();

                // Convert the encrypted stream to a printable string.
                // Dim s As String = Convert.ToBase64CharArray(ms.ToArray, 0, ms.Length) ' .ToBase64String(ms.ToArray)
                if (ms.ToArray().Length % 4 != 0)
                {
                    return Plaintext;
                }
                else
                {
                    return Convert.ToBase64String(ms.ToArray());
                }


            }
            catch (Exception ex)
            {
                // OnException(ErrorUpdate, str);
                return null;
            }
        }
        public string DecryptData(string encryptedtext)
        {

            // Convert the encrypted text string to a byte array.
            // encryptedtext = encryptedtext.PadRight((encryptedtext.Length + (encryptedtext.Length Mod 4)), "=")
            byte[] encryptedBytes = Convert.FromBase64String(encryptedtext);
            // Dim encryptedBytes() As Byte = Convert.FromBase64CharArray(encryptedtext)

            // Create the stream.
            System.IO.MemoryStream ms = new System.IO.MemoryStream();
            // Create the decoder to write to the stream.
            CryptoStream decStream = new CryptoStream(ms, TripleDes.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write);

            // Use the crypto stream to write the byte array to the stream.
            decStream.Write(encryptedBytes, 0, encryptedBytes.Length);
            decStream.FlushFinalBlock();

            // Convert the plaintext stream to a string.
            return System.Text.Encoding.Unicode.GetString(ms.ToArray());
        }


    }
