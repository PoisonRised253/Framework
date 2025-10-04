using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security;
using System.Security.Cryptography;
using System.Threading.Tasks;
using UnityEngine;

public class GlobalConfig
{
    public static GlobalConfig Instance;
    private const string ConfigServer = "http://poisondev.ddns.net/master.cfg";
    private const string ConfigPath = "master.cfg";
    //Properties for Cross-Project Config
    public static bool limitSpeed { get; private set; }
    public static bool includeDash { get; private set; }

    public static async Task<bool> GetConfig()
    {
        var ht = new HttpClient();
        var resp = await ht.GetAsync(ConfigServer);
        if (resp.IsSuccessStatusCode)
        {
            await File.WriteAllBytesAsync(ConfigPath, resp.Content.ReadAsByteArrayAsync().Result);
            return true;
        }
        return false;
    }
    
}

