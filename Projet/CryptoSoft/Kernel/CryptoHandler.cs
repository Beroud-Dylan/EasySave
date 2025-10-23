using Services;
using System.Security.Cryptography;
using System.Text.Json;

namespace Kernel
{
    public static class CryptoHandler
    {
        /// <summary>
        /// Get the information needed to encrypt anything with this software.
        /// </summary>
        private static ResultWithStatus<CryptoKeyData> GetCryptoKeyData()
        {
            try
            {
                CryptoKeyData? data;

                // We check if the crypto file exists
                if (!File.Exists(GlobalConstants.CryptoFilePath))
                {
                    byte[] key;
                    byte[] iv;

                    using (Aes aes = Aes.Create())
                    {
                        aes.KeySize = 256;
                        aes.GenerateKey();
                        aes.GenerateIV();

                        key = aes.Key;
                        iv = aes.IV;
                    }

                    // We serialize the JSON file
                    data = new CryptoKeyData()
                    {
                        Key = key,
                        IV = iv
                    };
                    string jsonText = JsonSerializer.Serialize<CryptoKeyData>(data);
                    File.WriteAllText(GlobalConstants.CryptoFilePath, jsonText);
                }
                else
                {
                    // We try to deserialize the JSON file
                    string jsonText = File.ReadAllText(GlobalConstants.CryptoFilePath);
                    data = JsonSerializer.Deserialize<CryptoKeyData>(jsonText);
                    if (data == null)
                    {
                        throw new Exception(string.Format(Translator.GetWordFromTranslation("crypto-handler-no-data-error"), GlobalConstants.CryptoFilePath));
                    }
                }

                return new ResultWithStatus<CryptoKeyData>(data);
            }
            catch(Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("crypto-handler-get-keys-error"), ex.Message);
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                return new ResultWithStatus<CryptoKeyData>(error);
            }
        }

        /// <summary>
        /// Function used to encrypt a file in a certain destination path.
        /// </summary>
        /// <param name="inputFile">The input file to encrypt.</param>
        /// <param name="outputFile">The output file to which the file will be copied but encrypted at the same time.</param>
        public static ResultWithStatus EncryptFile(string inputFile, string outputFile)
        {
            try
            {
                // We check if the input file exists
                if (!File.Exists(inputFile))
                {
                    throw new Exception(string.Format(Translator.GetWordFromTranslation("crypto-handler-no-input-file"), inputFile));
                }

                // We try to get the data needed to encrypt
                var resultFromGetData = GetCryptoKeyData();
                if (!resultFromGetData.Success) { throw new Exception(resultFromGetData.Error); }

                // We create the new encrypted ile
                using (Aes aes = Aes.Create())
                {
                    aes.Key = resultFromGetData.Data.Key;
                    aes.IV = resultFromGetData.Data.IV;

                    using (FileStream fsInput = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
                    using (FileStream fsOutput = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                    using (CryptoStream cryptoStream = new CryptoStream(fsOutput, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] buffer = new byte[8192];
                        int bytesRead;
                        while ((bytesRead = fsInput.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            cryptoStream.Write(buffer, 0, bytesRead);
                        }
                    }
                }
                return new ResultWithStatus();
            }
            catch(Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("crypto-handler-encrypt-file-error"), inputFile, outputFile, ex.Message);
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                return new ResultWithStatus<CryptoKeyData>(error);
            }
        }

        /// <summary>
        /// Function used to decrypt a file to another destination file.
        /// </summary>
        /// <param name="inputFile">The input file to decrypt.</param>
        /// <param name="outputFile">The output file to where the file will be decrypted.</param>
        public static ResultWithStatus DecryptFile(string inputFile, string outputFile)
        {
            try
            {
                // We check if the input file exists
                if (!File.Exists(inputFile))
                {
                    throw new Exception(string.Format(Translator.GetWordFromTranslation("crypto-handler-no-input-file"), inputFile));
                }

                // We try to get the data needed to encrypt
                var resultFromGetData = GetCryptoKeyData();
                if (!resultFromGetData.Success) { throw new Exception(resultFromGetData.Error); }

                // Déchiffrement du fichier
                using (Aes aes = Aes.Create())
                {
                    aes.Key = resultFromGetData.Data.Key;
                    aes.IV = resultFromGetData.Data.IV;

                    using (FileStream fsInput = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
                    using (FileStream fsOutput = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                    using (CryptoStream cryptoStream = new CryptoStream(fsInput, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        byte[] buffer = new byte[8192];
                        int bytesRead;
                        while ((bytesRead = cryptoStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fsOutput.Write(buffer, 0, bytesRead);
                        }
                    }
                }
                return new ResultWithStatus();
            }
            catch (Exception ex)
            {
                string error = string.Format(Translator.GetWordFromTranslation("crypto-handler-decrypt-file-error"), inputFile, outputFile, ex.Message);
                LogHandler.WriteInLog(error, LogLevel.ERROR);
                return new ResultWithStatus(error);
            }
        }
    }
}
