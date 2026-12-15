using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace W2
{

/// <summary>
/// GameKK Security Module (Dot 10):
/// - Dynamic runtime decoding of server endpoint & URLs (zero plaintext IP/URL in binary)
/// - Android APK signing certificate SHA-256 & package integrity verification (anti-repack)
/// - Client-Server HMAC-SHA256 challenge-response handshake builder
/// </summary>
public static class GameKKSecurity
{
    private const byte MAGIC_0 = 0x47;
    private const byte MAGIC_1 = 0x4B;
    private const byte PROTOCOL_VERSION = 2;
    private const int NONCE_LENGTH = 16;
    private const sbyte SUBCMD_HANDSHAKE_RESPONSE = -120;

    private const byte CLIENT_KIND_ANDROID = 1;
    private const byte CLIENT_KIND_PC = 2;

    private static readonly byte[] S_DATA = new byte[]
    {
        0x24, 0x51, 0x50, 0x09, 0x73, 0x5F, 0x13, 0x11, 0x92, 0xF8, 0x84, 0x95, 0x51, 0x3A, 0x32, 0x4B,
        0xD0, 0xA9, 0x9E, 0x0B, 0xC6, 0xE4, 0xF6, 0xE4, 0x35, 0xDE, 0x3F, 0x4F, 0x6E, 0x2B, 0xA3, 0xF8
    };

    private static readonly byte[] S_MASK = new byte[]
    {
        0xDE, 0xB7, 0x5C, 0x73, 0x77, 0x99, 0x92, 0x1F, 0xF2, 0xA3, 0xB4, 0xF2, 0x79, 0xDC, 0xBA, 0xC8,
        0x73, 0x9F, 0x45, 0x73, 0x9D, 0x80, 0x28, 0xE9, 0xF6, 0x54, 0x71, 0xEB, 0x86, 0x5D, 0xB7, 0xAB
    };

    private static readonly byte[] ENC_SERVER_NAME = new byte[] { 0x6B, 0x2A, 0x07, 0xEC, 0xE3, 0x8C };
    private const int SEED_SERVER_NAME = 0x1F;

    private static readonly byte[] ENC_SERVER_HOST = new byte[]
    {
        0x56, 0xB0, 0x95, 0xEA, 0xD0, 0x32, 0x0F, 0x72, 0x6E, 0x50, 0xAF, 0x8E, 0xE2
    };
    private const int SEED_SERVER_HOST = 0x5A;

    private static readonly byte[] ENC_HOME_URL = new byte[]
    {
        0x22, 0x1D, 0xFC, 0xD7, 0xB5, 0xDF, 0x2B, 0x0C, 0x73, 0x57, 0xB0,
        0xB1, 0x8D, 0xED, 0xD2, 0x29, 0x0B, 0x77, 0x4A, 0xA5, 0x8F, 0xFA
    };
    private const int SEED_HOME_URL = 0x3D;

    private static readonly byte[] ENC_EXPECTED_PKG = new byte[]
    {
        0x1D, 0xF2, 0xD1, 0xF5, 0x9D, 0x78, 0x55, 0x32, 0x1D, 0xFE, 0x9A, 0xBD, 0x81, 0x7E
    };
    private const int SEED_EXPECTED_PKG = 0x71;

    private static readonly byte[] ENC_EXPECTED_CERT = new byte[]
    {
        0x85, 0xE4, 0xAA, 0x37, 0x14, 0x0A, 0x5B, 0xBE, 0x91, 0xF8, 0xA6, 0x34, 0x61, 0x76, 0x50, 0xB0,
        0x91, 0xF6, 0x9E, 0xC7, 0x2D, 0x0B, 0x1D, 0x43, 0xAF, 0x8A, 0x94, 0xB3, 0x22, 0x05, 0x65, 0x36,
        0xA2, 0xF6, 0xFB, 0xDE, 0x4F, 0x1C, 0x72, 0x2C, 0xB8, 0x90, 0x86, 0xD0, 0x41, 0x14, 0x74, 0x52,
        0xC5, 0x95, 0x8D, 0xE6, 0xC9, 0x28, 0x0B, 0x69, 0x3C, 0xA1, 0xF5, 0xEE, 0xCC, 0x2C, 0x04, 0x64
    };
    private const int SEED_EXPECTED_CERT = 0xA4;

    private static readonly byte[] ENC_PC_FP = new byte[]
    {
        0x7F, 0x1C, 0x3D, 0xCA, 0xE4, 0x90, 0xAD, 0x47, 0x01
    };
    private const int SEED_PC_FP = 0x2B;

    private static readonly object _initLock = new object();
    private static bool _integrityChecked;
    private static bool _integrityPassed = true;
    private static string _runtimeFingerprint = string.Empty;

    public static string GetServerName()
    {
        return DecodeString(ENC_SERVER_NAME, SEED_SERVER_NAME);
    }

    public static string GetServerHost()
    {
        return DecodeString(ENC_SERVER_HOST, SEED_SERVER_HOST);
    }

    public static int GetServerPort()
    {
        return (0x1C36 << 1); // 14444
    }

    public static string GetHomeUrl()
    {
        return DecodeString(ENC_HOME_URL, SEED_HOME_URL);
    }

    public static string GetTamperWarningMessage()
    {
        return "Phiên bản giả mạo hoặc đã bị chỉnh sửa. Vui lòng tải bản chính thức từ trang chủ GameKK!";
    }

    public static void WarmUp()
    {
        EnsureIntegrityChecked();
    }

    public static bool IsApkSignatureValid()
    {
        EnsureIntegrityChecked();
        return _integrityPassed;
    }

    public static bool ValidateBeforeConnect(string host, int port)
    {
        EnsureIntegrityChecked();
        if (!_integrityPassed)
        {
            return false;
        }
        if (string.IsNullOrEmpty(host) || port != GetServerPort())
        {
            return false;
        }
        string expectedHost = GetServerHost();
#if UNITY_EDITOR
        if (host == "127.0.0.1" || host == "localhost")
        {
            return true;
        }
#endif
        return string.Equals(host.Trim(), expectedHost, StringComparison.Ordinal);
    }

    public static Message TryBuildHandshakeResponse(myReader reader)
    {
        if (reader == null || reader.available() < 3 + NONCE_LENGTH)
        {
            return null;
        }
        byte b0 = (byte)reader.readSByte();
        byte b1 = (byte)reader.readSByte();
        byte ver = (byte)reader.readSByte();
        if (b0 != MAGIC_0 || b1 != MAGIC_1 || ver != PROTOCOL_VERSION)
        {
            return null;
        }
        byte[] nonce = new byte[NONCE_LENGTH];
        for (int i = 0; i < NONCE_LENGTH; i++)
        {
            nonce[i] = (byte)reader.readSByte();
        }

        EnsureIntegrityChecked();
#if UNITY_ANDROID && !UNITY_EDITOR
        byte clientKind = CLIENT_KIND_ANDROID;
#else
        byte clientKind = CLIENT_KIND_PC;
#endif
        string fp = string.IsNullOrEmpty(_runtimeFingerprint) ? DecodeString(ENC_PC_FP, SEED_PC_FP) : _runtimeFingerprint;
        byte[] sig = ComputeHmac(nonce, clientKind, fp);

        Message msg = new Message((sbyte)-29);
        msg.writer().writeByte(SUBCMD_HANDSHAKE_RESPONSE);
        msg.writer().writeByte(PROTOCOL_VERSION);
        msg.writer().writeByte(clientKind);
        msg.writer().writeUTF(fp);
        msg.writer().writeUnsignedByte((byte)sig.Length);
        msg.writer().writeUnsignedByte(sig);
        return msg;
    }

    private static void EnsureIntegrityChecked()
    {
        if (_integrityChecked)
        {
            return;
        }
        lock (_initLock)
        {
            if (_integrityChecked)
            {
                return;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                string expectedPkg = DecodeString(ENC_EXPECTED_PKG, SEED_EXPECTED_PKG);
                string expectedCert = DecodeString(ENC_EXPECTED_CERT, SEED_EXPECTED_CERT);
                string actualPkg = Application.identifier ?? string.Empty;
                string actualCert = ReadAndroidSigningCertSha256();
                _runtimeFingerprint = actualCert ?? string.Empty;
                _integrityPassed = string.Equals(actualPkg, expectedPkg, StringComparison.Ordinal)
                    && string.Equals(_runtimeFingerprint, expectedCert, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception)
            {
                _runtimeFingerprint = string.Empty;
                _integrityPassed = false;
            }
#else
            _runtimeFingerprint = DecodeString(ENC_PC_FP, SEED_PC_FP);
            _integrityPassed = true;
#endif
            _integrityChecked = true;
        }
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private static string ReadAndroidSigningCertSha256()
    {
        string expectedCert = DecodeString(ENC_EXPECTED_CERT, SEED_EXPECTED_CERT);
        using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
        using (AndroidJavaObject pm = activity.Call<AndroidJavaObject>("getPackageManager"))
        {
            string pkgName = activity.Call<string>("getPackageName");
            int sdkInt = 0;
            try
            {
                using (AndroidJavaClass buildVer = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    sdkInt = buildVer.GetStatic<int>("SDK_INT");
                }
            }
            catch (Exception)
            {
                sdkInt = 0;
            }

            AndroidJavaObject[] signatures = null;
            if (sdkInt >= 28)
            {
                try
                {
                    using (AndroidJavaObject pkgInfo = pm.Call<AndroidJavaObject>("getPackageInfo", pkgName, 0x08000000))
                    using (AndroidJavaObject signingInfo = pkgInfo.Get<AndroidJavaObject>("signingInfo"))
                    {
                        if (signingInfo != null)
                        {
                            bool hasMultiple = signingInfo.Call<bool>("hasMultipleSigners");
                            signatures = hasMultiple
                                ? signingInfo.Call<AndroidJavaObject[]>("getApkContentsSigners")
                                : signingInfo.Call<AndroidJavaObject[]>("getSigningCertificateHistory");
                        }
                    }
                }
                catch (Exception)
                {
                    signatures = null;
                }
            }

            if (signatures == null || signatures.Length == 0)
            {
                using (AndroidJavaObject pkgInfo = pm.Call<AndroidJavaObject>("getPackageInfo", pkgName, 64))
                {
                    signatures = pkgInfo.Get<AndroidJavaObject[]>("signatures");
                }
            }

            if (signatures == null || signatures.Length == 0)
            {
                return string.Empty;
            }

            string firstHash = string.Empty;
            using (SHA256 sha = SHA256.Create())
            {
                for (int i = 0; i < signatures.Length; i++)
                {
                    if (signatures[i] == null)
                    {
                        continue;
                    }
                    byte[] certBytes = signatures[i].Call<byte[]>("toByteArray");
                    if (certBytes == null || certBytes.Length == 0)
                    {
                        continue;
                    }
                    byte[] hash = sha.ComputeHash(certBytes);
                    string hex = BytesToUpperHex(hash);
                    if (string.IsNullOrEmpty(firstHash))
                    {
                        firstHash = hex;
                    }
                    if (string.Equals(hex, expectedCert, StringComparison.OrdinalIgnoreCase))
                    {
                        return hex;
                    }
                }
            }
            return firstHash;
        }
    }

    private static string BytesToUpperHex(byte[] data)
    {
        StringBuilder sb = new StringBuilder(data.Length * 2);
        for (int i = 0; i < data.Length; i++)
        {
            sb.Append(data[i].ToString("X2"));
        }
        return sb.ToString();
    }
#endif

    private static byte[] ComputeHmac(byte[] nonce, byte clientKind, string appFingerprint)
    {
        byte[] fpBytes = Encoding.UTF8.GetBytes(appFingerprint ?? string.Empty);
        byte[] payload = new byte[nonce.Length + 1 + fpBytes.Length];
        Buffer.BlockCopy(nonce, 0, payload, 0, nonce.Length);
        payload[nonce.Length] = clientKind;
        Buffer.BlockCopy(fpBytes, 0, payload, nonce.Length + 1, fpBytes.Length);

        byte[] key = DeriveSecret();
        using (HMACSHA256 hmac = new HMACSHA256(key))
        {
            return hmac.ComputeHash(payload);
        }
    }

    private static byte[] DeriveSecret()
    {
        byte[] outBytes = new byte[S_DATA.Length];
        for (int i = 0; i < S_DATA.Length; i++)
        {
            int x = S_DATA[i] ^ S_MASK[i];
            outBytes[i] = (byte)((x - (i * 17 + 9)) & 0xFF);
        }
        return outBytes;
    }

    private static string DecodeString(byte[] enc, int seed)
    {
        byte[] buf = new byte[enc.Length];
        for (int i = 0; i < enc.Length; i++)
        {
            int k = (seed + i * 31 + 13) & 0xFF;
            buf[i] = (byte)(enc[i] ^ k);
        }
        return Encoding.UTF8.GetString(buf);
    }
}

}
