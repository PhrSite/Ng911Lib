/////////////////////////////////////////////////////////////////////////////////////
//  File:   CryptoUtils.cs                                          16 Nov 26 PHR
/////////////////////////////////////////////////////////////////////////////////////

using System.Text;
using System.Security.Cryptography;

namespace Ng911Lib.Crypto;

/// <summary>
/// Static class that contains functions for encrypting and decrypting data.
/// </summary>
public static class CryptoUtils
{
    /// <summary>
    /// Encrypts a string into a byte array using the AES encryption algorithm in Cipher Block Chaining
    /// (CBC) mode with a 256-bit key.
    /// </summary>
    /// <remarks>
    /// Use the DecryptString function to decrypt text that was encrypted with this function.
    /// </remarks>
    /// <param name="PlainText">String to encrypt.</param>
    /// <param name="Key">Cipher key to use. Must be 32 bytes long.</param>
    /// <param name="IV">Initialization vector to use. Must be 16 bytes long.</param>
    /// <exception cref="ArgumentNullException">Thrown if PlainText, Key or IV are null or of zero length.</exception>
    /// <exception cref="ArgumentException">Thrown if Key is not 32 bytes long or if IV is not 16 bytes long.</exception>
    /// <returns>A byte array containing the encrypted bytes.</returns>
    public static byte[] EncryptString(string PlainText, byte[] Key, byte[] IV)
    {
        // Check arguments.
        if (PlainText == null || PlainText.Length <= 0)
            throw new ArgumentNullException("plainText");
        if (Key == null || Key.Length <= 0)
            throw new ArgumentNullException("Key");
        if (IV == null || IV.Length <= 0)
            throw new ArgumentNullException("IV");
        if (Key.Length != 32)
            throw new ArgumentException("Key must be 32 bytes long");
        if (IV.Length != 16)
            throw new ArgumentException("IV must be 16 bytes long");

        // Create an Aes object with the specified key and IV.
        Aes aes = Aes.Create();
        aes.Key = Key;
        aes.IV = IV;

        // Create an encryptor to perform the stream transform.
        ICryptoTransform Encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        
        // Create the streams
        MemoryStream memoryStream = new MemoryStream();
        CryptoStream cryptoStream = new CryptoStream(memoryStream, Encryptor, CryptoStreamMode.Write);
        StreamWriter streamWriter = new StreamWriter(cryptoStream);
        streamWriter.Write(PlainText);
        // Must close the StreamWriter to be able to read the memory stream
        streamWriter.Close();
        byte[] EncryptedResult = memoryStream.ToArray();
        cryptoStream.Close();
        memoryStream.Close();

        return EncryptedResult;
    }

    /// <summary>
    /// Encrypts a string into a base64 encoded string using the AES encryption algorithm in Cipher Block Chaining (CBC) 
    /// mode with a 256-bit key.
    /// </summary>
    /// <remarks>
    /// Uses the DecryptBase64String function to decrypt text that was encrypted with this function.
    /// </remarks>
    /// <param name="PlainText">String to encrypt.</param>
    /// <param name="Key">Cipher key to use. Must be 32 bytes long.</param>
    /// <param name="IV">Initialization vector to use. Must be 16 bytes long.</param>
    /// <returns>Returns a base64 encoding of the encrypted bytes.</returns>
    public static string EncryptToBase64String(string PlainText, byte[] Key, byte[] IV)
    {
        return Convert.ToBase64String(EncryptString(PlainText, Key, IV));
    }

    /// <summary>
    /// Decrypts an encrypted base64 encoded byte using the AES algorithm in Cipher Block Chaining (CBC) mode with a 256-bit key.
    /// </summary>
    /// <remarks>
    /// Use this function to decrypt text that was encrypted with the EncryptToBase64String function.
    /// </remarks>
    /// <param name="CipherTextBase64">Base64 encoded byte array to decrypt.</param>
    /// <param name="Key">Cipher key to use. Must be 32 bytes long.</param>
    /// <param name="IV">Initialization vector to use. Must be 16 bytes long.</param>
    /// <returns>Returns the decrypted string.</returns>
    public static string DecryptBase64String(string CipherTextBase64, byte[] Key, byte[] IV)
    {
        return DecryptString(Convert.FromBase64String(CipherTextBase64), Key, IV);
    }

    /// <summary>
    /// Decrypts a string from an encrypted byte array using the AES algoritm in Cipher Block Chaining (CBC) mode with a
    /// 256-bit key.
    /// </summary>
    /// <remarks>
    /// Use this function to decrypt text that was encrypted with the EncryptString function.
    /// </remarks>
    /// <param name="CipherText">Encrypted byte array.</param>
    /// <param name="Key">Cipher key to use. Must be 32 bytes long.</param>
    /// <param name="IV">Initialization vector to use. Must be 16 bytes
    /// long.</param>
    /// <exception cref="ArgumentNullException">Thrown if PlainText, Key or IV are null or of zero length.</exception>
    /// <exception cref="ArgumentException">Thrown if Key is not 32 bytes long or if IV is not 16 bytes long.</exception>
    /// <returns>Returns the decrypted string.</returns>
    public static string DecryptString(byte[] CipherText, byte[] Key, byte[] IV)
    {
        // Check arguments.
        if (CipherText == null || CipherText.Length <= 0)
            throw new ArgumentNullException("cipherText");
        if (Key == null || Key.Length <= 0)
            throw new ArgumentNullException("Key");
        if (IV == null || IV.Length <= 0)
            throw new ArgumentNullException("IV");
        if (Key.Length != 32)
            throw new ArgumentException("Key must be 32 bytes long");
        if (IV.Length != 16)
            throw new ArgumentException("IV must be 16 bytes long");

        string Plaintext;

        // Create an Aes object with the specified key and IV.
        Aes aes = Aes.Create();
        aes.Key = Key;
        aes.IV = IV;

        // Create a decryptor to perform the stream transform.
        ICryptoTransform Decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

        // Create the streams used for decryption.
        MemoryStream memoryStream = new MemoryStream(CipherText);
        CryptoStream cryptoStream = new CryptoStream(memoryStream, Decryptor, CryptoStreamMode.Read);
        StreamReader streamReader = new StreamReader(cryptoStream);

        // Read the decrypted bytes from the decrypting stream and place them in a string.
        Plaintext = streamReader.ReadToEnd();
        streamReader.Close();
        cryptoStream.Close();
        memoryStream.Close();

        return Plaintext;
    }

    /// <summary>
    /// Builds the value portion of an Authorization header for HTTP requests. See RFC 7617. 
    /// </summary>
    /// <param name="userName">UserRole name</param>
    /// <param name="password">The user's password</param>
    /// <returns>Returns a string to use for the Authorization header of an HTTP request.</returns>
    public static string BuildBasicAuthHeader(string userName, string password)
    {
        string UnPw = string.Format("{0}:{1}", userName, password);
        Encoding Enc = Encoding.GetEncoding("iso-8859-1");
        byte[] UnPwBytes = Enc.GetBytes(UnPw);
        return "Basic " + Convert.ToBase64String(UnPwBytes);
    }

    /// <summary>
    /// Gets the username and password from a Basic Authrization header.
    /// </summary>
    /// <param name="AuthHeader">Value of the Authorization HTTP header as described in RFC 7617.</param>
    /// <param name="userName">Output. User Name</param>
    /// <param name="password">Output. Password</param>
    /// <returns>Return true if the header value is value. Return false if it not valid. Do not use the userName and password 
    /// output parameters if this function returns false.</returns>
    public static bool GetBasicAuthUserNameAndPassword(string AuthHeader, out string userName, out string password)
    {
        userName = null;
        password = null;
        if (string.IsNullOrEmpty(AuthHeader) == true)
            return false;

        if (AuthHeader.IndexOf("Basic") != 0)
            return false;

        string EncUserNameAndPassword = AuthHeader.Substring("Basic ".Length).Trim();

        Encoding Encoding = Encoding.GetEncoding("iso-8859-1");
        string UsernamePassword = Encoding.GetString(Convert.FromBase64String(EncUserNameAndPassword));

        int SepIdx = UsernamePassword.IndexOf(':');
        if (SepIdx < 0)
            return false;

        userName = UsernamePassword.Substring(0, SepIdx);
        password = UsernamePassword.Substring(SepIdx + 1);
        if (string.IsNullOrEmpty(userName) == true || string.IsNullOrEmpty(password) == true)
            return false;
        else
            return true;
    }
}
