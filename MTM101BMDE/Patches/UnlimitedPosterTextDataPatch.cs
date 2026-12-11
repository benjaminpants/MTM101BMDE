using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace MTM101BaldAPI.Patches
{

    [HarmonyPatch(typeof(TextTextureGenerator))]
    [HarmonyPatch("LoadPosterData")]
    [HarmonyPriority(Priority.First)]
    class UnlimitedPosterTextDataPatch
    {
        static void Prefix(PosterObject poster, ref TMP_Text[] ___textureTMPPre)
        {
            if (poster.textData.Length > ___textureTMPPre.Length)
            {
                int originalLength = ___textureTMPPre.Length;
                Array.Resize(ref ___textureTMPPre, poster.textData.Length);

                for (int i = originalLength; i < poster.textData.Length; i++)
                {
                    ___textureTMPPre[i] = GameObject.Instantiate(___textureTMPPre[0], ___textureTMPPre[0].transform.parent);
                    ___textureTMPPre[i].gameObject.name = $"TextureTMPPre ({i})";
                }
            }
        }
    }
}
