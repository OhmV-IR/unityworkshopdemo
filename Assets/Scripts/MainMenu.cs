using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using System.Net;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button hostBtn;
    [SerializeField] private Button clientBtn;
    [SerializeField] private TMP_InputField ipInput;
    [SerializeField] private TMP_InputField portInput;

    void Start()
    {
#if UNITY_SERVER
            Debug.Log("Dedicated server starting...");
            NetworkManager.Singleton.StartServer();
            return;
#endif
        hostBtn.onClick.AddListener(OnHostBtnClick);
        clientBtn.onClick.AddListener(OnClientBtnClick);
    }

    void OnHostBtnClick()
    {
        gameObject.SetActive(false);
        NetworkManager.Singleton.StartHost();
    }

    void OnClientBtnClick()
    {
        if (!int.TryParse(portInput.text, out int port))
        {
            Debug.LogError("Invalid port entered");
            return;
        }
        UnityTransport transportLayer = NetworkManager.Singleton.GetComponent<UnityTransport>();
        IPAddress ip;
        if (ipInput.text != "127.0.0.1")
        {
            ip = GetResolvedAddress(ipInput.text);
        } else {
            ip = IPAddress.Loopback; // 127.0.0.1
        }
        transportLayer.SetConnectionData(ip.ToString(), (ushort)port);
        gameObject.SetActive(false);
        NetworkManager.Singleton.StartClient();
    }

    IPAddress GetResolvedAddress(string localIp)
    {
        IPHostEntry dnsLookup = Dns.GetHostEntry(localIp);
        IPAddress ip = null;
        if (dnsLookup.AddressList.Length == 1)
        {
            ip = dnsLookup.AddressList[0].MapToIPv4();
        }
        else
        {
            ip = dnsLookup.AddressList[dnsLookup.AddressList.Length].MapToIPv4();
        }
        if (ip == null)
        {
            Debug.LogError("Failed to get ip from dns");
            return null;
        }
        Debug.Log("DNS resolved ip: " + ip.ToString());
        return ip;
    }
}
