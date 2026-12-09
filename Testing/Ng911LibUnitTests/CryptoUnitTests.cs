/////////////////////////////////////////////////////////////////////////////////////
//  File:   CryptoUnitTests.cs                                      8 Dec 26 PHR
/////////////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Text;
using Ng911CertUtils;
using Ng911Lib.Crypto;

namespace UnitTests;

/// <summary>
/// Unit tests for the CryptoUtils class
/// </summary>
[Trait("Category", "unit")]
public class CryptoUnitTests
{
    private const int AesKeyLength = 32;
    private const int AesIvLength = 16;

    private byte[] m_AesKey = new byte[AesKeyLength];

    private byte[] m_AesIv = new byte[AesIvLength];

    public CryptoUnitTests()
    {
        // Initialize the AES key and the Initialization Vector (IV)
        Random Rnd = new Random();
        Rnd.NextBytes(m_AesKey);
        Rnd.NextBytes(m_AesIv);
    }

    [Fact]
    public void TestEncryptDecryptString()
    {
        string ClearText = "This is some basic test";
        byte[] EncryptedString = CryptoUtils.EncryptString(ClearText, m_AesKey, m_AesIv);
        string DecryptedText = CryptoUtils.DecryptString(EncryptedString, m_AesKey, m_AesIv);
        Assert.True(ClearText == DecryptedText, "Text encrypt/decrypt failed");
    }

    [Fact]
    public void TestEncryptDecryptBase64()
    {
        string ClearText = "This is some basic test";
        string EncryptedBase64String = CryptoUtils.EncryptToBase64String(ClearText, m_AesKey, m_AesIv);
        string DecryptedText = CryptoUtils.DecryptBase64String(EncryptedBase64String, m_AesKey, m_AesIv);
        Assert.True(ClearText == DecryptedText, "Base64 string encrypt/decrypt failed");
    }

    [Fact]
    public void TestBasicAuthHeader()
    {
        string UserName = "JohnDoe";
        string Password = "password";

        string strAuthHeaderValue = CryptoUtils.BuildBasicAuthHeader(UserName, Password);
        string RetrievedUserName = null;
        string RetrievedPassword = null;
        CryptoUtils.GetBasicAuthUserNameAndPassword(strAuthHeaderValue, out RetrievedUserName, out RetrievedPassword);
        Assert.True(UserName == RetrievedUserName, "User name mismatch");
        Assert.True(Password == RetrievedPassword, "Password mismatch");
    }
}
