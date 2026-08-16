using Lumbre.Game.Client.Config;
using Lumbre.Game.Client.World;
using UnityEngine;

namespace Lumbre.Game.Client.NPC
{
    public sealed class H11MerchantController : H11NpcController
    {
        [SerializeField] private H11ItemDefinitionAsset[] stock;

        public H11ItemDefinitionAsset[] Stock => stock;

        public void ConfigureStock(H11ItemDefinitionAsset[] definitions)
        {
            stock = definitions;
        }

        public bool BuyFirstAvailable()
        {
            return stock != null && stock.Length > 0 && WorldRuntime != null
                && WorldRuntime.TryBuy(stock[0].itemId);
        }

        public bool Sell(string itemId, int quantity = 1)
        {
            return WorldRuntime != null && WorldRuntime.TrySell(itemId, quantity);
        }
    }
}
