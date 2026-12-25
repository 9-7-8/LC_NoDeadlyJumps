using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Unity.Collections;
using Unity.Netcode;

namespace NoDeadlyJumpsMod
{
    /// <summary>Every player builds the interior on their own machine from the same seed, so everyone must take out the
    /// same tiles, or the walls would be in different places for each player. Only the host's list counts: each client
    /// asks the host for it once it has loaded, and the host sends it again when its settings change. A client that
    /// never hears back (the host doesn't have this mod) takes nothing out, like the host.</summary>
    [HarmonyPatch]
    internal static class Sync
    {
        const string Ask = "nine78.nodeadlyjumps.ask", List = "nine78.nodeadlyjumps.list";
        static List<string> fromHost;   // null until the host sends its list
        static bool warned;
        const int EmptyMessageBytes = 4;    // the "ask" message carries nothing
        const int ListHeadroomBytes = 16;   // room for the text's length next to the text itself

        static NetworkManager Net => NetworkManager.Singleton;
        static bool IsHost => Net == null || !Net.IsClient || Net.IsServer;   // single player / main menu: our own list

        /// <summary>The list to use when building an interior now.</summary>
        internal static List<string> Current()
        {
            if (IsHost) return Tiles.OwnList();
            if (fromHost != null) return fromHost;
            if (!warned) { warned = true; Plugin.Log.LogWarning("The host hasn't sent a list of tiles to take out (it may not have No Deadly Jumps), so none are taken out: everyone gets the same interior."); }
            return new List<string>();
        }

        /// <summary>The lobby has loaded and the network is up: the host starts answering, a client asks for the list.</summary>
        [HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.Start)), HarmonyPostfix]
        static void Started()
        {
            fromHost = null; warned = false;
            var mm = Net?.CustomMessagingManager;
            if (mm == null) return;
            if (Net.IsServer)
            {
                mm.RegisterNamedMessageHandler(Ask, (sender, _) => SendTo(sender));
            }
            else
            {
                mm.RegisterNamedMessageHandler(List, (_, reader) =>
                {
                    reader.ReadValueSafe(out string text);
                    fromHost = text.Split('\n').Where(s => s.Length > 0).ToList();
                    Plugin.Log.LogInfo("The host's list of tiles to take out: " + (fromHost.Count == 0 ? "none" : string.Join(", ", fromHost)));
                });
                using (var w = new FastBufferWriter(EmptyMessageBytes, Allocator.Temp)) mm.SendNamedMessage(Ask, NetworkManager.ServerClientId, w);
            }
        }

        static void SendTo(ulong client)
        {
            var mm = Net?.CustomMessagingManager;
            if (mm == null || !Net.IsServer || client == NetworkManager.ServerClientId) return;
            string text = string.Join("\n", Tiles.OwnList());
            using (var w = new FastBufferWriter(FastBufferWriter.GetWriteSize(text) + ListHeadroomBytes, Allocator.Temp))
            {
                w.WriteValueSafe(text);
                mm.SendNamedMessage(List, client, w, NetworkDelivery.ReliableFragmentedSequenced);
            }
        }

        /// <summary>The host's settings changed: tell everyone.</summary>
        internal static void SendAll()
        {
            if (Net == null || !Net.IsServer) return;
            foreach (var id in Net.ConnectedClientsIds.ToList()) SendTo(id);
        }
    }
}
